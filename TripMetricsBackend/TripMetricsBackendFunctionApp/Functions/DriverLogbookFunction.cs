using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

using System.Net;
using System.Text.Json;

using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Interfaces;
using Microsoft.Extensions.Logging;

namespace TripMetricsBackendFunctionApp.Functions
{
    public class DriverLogbookFunction
    {
        private readonly IDriverLogbookRepository _driverLogbookRepository;
        private readonly IUserRepository _userRepository;
        private readonly IDriverStatisticsRepository _driverStatisticsRepository;
        private readonly IGPSPositionRepository _gpsPositionRepository;
        private readonly IUserAchievementRepository _userAchievementRepository;

        public DriverLogbookFunction(
            IDriverLogbookRepository driverLogbookRepository,
            IUserRepository userRepository,
            IDriverStatisticsRepository driverStatisticsRepository,
            IGPSPositionRepository gpsPositionRepository,
            IUserAchievementRepository userAchievementRepository)
        {
            _driverLogbookRepository = driverLogbookRepository;
            _userRepository = userRepository;
            _driverStatisticsRepository = driverStatisticsRepository;
            _gpsPositionRepository = gpsPositionRepository;
            _userAchievementRepository = userAchievementRepository;
        }

        [Function("AddDriverLogbookWithGPS")]
        public async Task<HttpResponseData> AddDriverLogbookWithGPS(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "driverlogbooks")] HttpRequestData req,
            FunctionContext executionContext)
        {
            var logger = executionContext.GetLogger("AddDriverLogbookWithGPS");
            try
            {
                var requestBody = await req.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(requestBody))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Request body is empty.");
                    return badResponse;
                }

                DriverLogbookWithGPSInput input;
                try
                {
                    input = JsonSerializer.Deserialize<DriverLogbookWithGPSInput>(requestBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                catch (JsonException)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid JSON format.");
                    return badResponse;
                }

                if (input == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Input data is missing.");
                    return badResponse;
                }

                // Validate required fields
                if (string.IsNullOrWhiteSpace(input.U_Id))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("U_Id is required.");
                    return badResponse;
                }
                if (input.GPSPositions == null || !input.GPSPositions.Any())
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("At least one GPS position is required.");
                    return badResponse;
                }
                if (input.Start_Date_Time == default || input.End_Date_Time == default)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Start_Date_Time and End_Date_Time are required.");
                    return badResponse;
                }
                if (input.DistanceKm <= 0)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("DistanceKm must be greater than zero.");
                    return badResponse;
                }
                if (input.TopSpeedKmH < 0)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("TopSpeedKmH cannot be negative.");
                    return badResponse;
                }
                if (input.GPSPositions.Any(g => string.IsNullOrWhiteSpace(g.GPS_Coordinates)))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("All GPS positions must have valid coordinates.");
                    return badResponse;
                }

                var user = await _userRepository.GetByIdAsync(input.U_Id);
                if (user == null)
                {
                    var notFound = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFound.WriteStringAsync("User not found.");
                    return notFound;
                }

                // Only fetch logbooks for this user with the same Date_Time (to optimize duplicate check)
                var existingLogbooks = (await _driverLogbookRepository.GetByUserIdAsync(input.U_Id))
                    .Where(l => l.Start_Date_Time == input.Start_Date_Time && l.End_Date_Time == input.End_Date_Time)
                    .ToList();

                // Duplicate check: block only if the sequence of GPS positions (both coordinates and timestamps) is exactly the same
                bool isDuplicate = existingLogbooks.Any(l =>
                    l.GPSPositions.Count == input.GPSPositions.Count &&
                    l.GPSPositions
                        .OrderBy(g => g.Date_Time)
                        .Zip(
                            input.GPSPositions.OrderBy(ig => ig.Date_Time)
                                .Select(ig => new GPSPosition
                                {
                                    Date_Time = DateTime.SpecifyKind(ig.Date_Time, DateTimeKind.Utc),
                                    GPS_Coordinates = ig.GPS_Coordinates
                                }),
                            (dbGps, inputGps) =>
                                dbGps.Date_Time == inputGps.Date_Time &&
                                dbGps.GPS_Coordinates == inputGps.GPS_Coordinates
                        )
                        .All(match => match)
                );

                if (isDuplicate)
                {
                    var conflict = req.CreateResponse(HttpStatusCode.Conflict);
                    await conflict.WriteStringAsync("Duplicate logbook detected.");
                    return conflict;
                }

                // Create new DriverLogbooks entity
                var logbook = new DriverLogbook
                {
                    U_Id = input.U_Id,
                    Start_Date_Time = DateTime.SpecifyKind(input.Start_Date_Time, DateTimeKind.Utc),
                    DistanceKm = input.DistanceKm,
                    End_Date_Time = DateTime.SpecifyKind(input.End_Date_Time, DateTimeKind.Utc),
                    TopSpeedKmH = input.TopSpeedKmH,
                    GPSPositions = input.GPSPositions
                        .Select(g => new GPSPosition
                        {
                            Date_Time = DateTime.SpecifyKind(g.Date_Time, DateTimeKind.Utc),
                            GPS_Coordinates = g.GPS_Coordinates
                        })
                        .ToList()
                };

                await _driverLogbookRepository.AddAsync(logbook);
                await _userAchievementRepository.UpdateUserAchievementsProgressAsync(logbook.U_Id);
                await UpdateDriverStatisticsAsync(input.U_Id);

                var response = req.CreateResponse(HttpStatusCode.Created);
                await response.WriteAsJsonAsync(logbook);
                return response;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while processing AddDriverLogbookWithGPS.");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("An unexpected error occurred.");
                return errorResponse;
            }
        }

        [Function("GetDriverLogbooksForUser")]
        public async Task<HttpResponseData> GetDriverLogbooksForUser(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "driverlogbooks/user/{userId}")] HttpRequestData req,
            string userId,
            FunctionContext executionContext)
        {
            var logger = executionContext.GetLogger("GetDriverLogbooksForUser");
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                var notFound = req.CreateResponse(HttpStatusCode.NotFound);
                await notFound.WriteStringAsync("User not found.");
                return notFound;
            }

            var logbooks = (await _driverLogbookRepository.GetByUserIdAsync(userId)).ToList();
            var logbookIds = logbooks.Select(l => l.DL_Id).ToList();

            var allGpsPositions = await _gpsPositionRepository.GetByLogbookIdsAsync(logbookIds);

            var gpsLookup = allGpsPositions
                .GroupBy(g => g.DL_Id)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var logbook in logbooks)
            {
                gpsLookup.TryGetValue(logbook.DL_Id, out var gpsList);
                logbook.GPSPositions = gpsList ?? new List<GPSPosition>();
            }

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(logbooks);
            return response;
        }

        [Function("GetAllGPSPositionsForUser")]
        public async Task<HttpResponseData> GetAllGPSPositionsForUser(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "gpspositions/user/{userId}")] HttpRequestData req,
            string userId,
            FunctionContext executionContext)
        {
            var logger = executionContext.GetLogger("GetAllGPSPositionsForUser");
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                var notFound = req.CreateResponse(HttpStatusCode.NotFound);
                await notFound.WriteStringAsync("User not found.");
                return notFound;
            }

            var logbooks = (await _driverLogbookRepository.GetByUserIdAsync(userId)).ToList();
            if (!logbooks.Any())
            {
                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteAsJsonAsync(new List<string>());
                return response;
            }

            var logbookIds = logbooks.Select(l => l.DL_Id).ToList();
            var allGpsPositions = await _gpsPositionRepository.GetByLogbookIdsAsync(logbookIds);

            var gpsCoordinates = allGpsPositions
                .Where(g => !string.IsNullOrWhiteSpace(g.GPS_Coordinates))
                .Select(g => g.GPS_Coordinates)
                .ToList();

            var okResponse = req.CreateResponse(HttpStatusCode.OK);
            await okResponse.WriteAsJsonAsync(gpsCoordinates);
            return okResponse;
        }

        public class DriverLogbookWithGPSInput
        {
            public string U_Id { get; set; }
            public DateTime Start_Date_Time { get; set; }
            public DateTime End_Date_Time { get; set; }
            public double DistanceKm { get; set; }
            public double TopSpeedKmH { get; set; } // Add the property
            public List<GPSPositionInput> GPSPositions { get; set; }
        }

        public class GPSPositionInput
        {
            //[Column(TypeName = "datetime2(3)")]
            public DateTime Date_Time { get; set; }
            public string GPS_Coordinates { get; set; }
        }

        private async Task UpdateDriverStatisticsAsync(string userId)
        {
            // Get all logbooks for the user
            var logbooks = await _driverLogbookRepository.GetByUserIdAsync(userId);
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null) return;

            var totalTrips = logbooks.Count();
            var totalDistance = logbooks.Sum(l => l.DistanceKm);
            var totalDrivingHours = logbooks.Sum(l => (l.End_Date_Time - l.Start_Date_Time).TotalHours);
            var averageDistance = totalTrips > 0 ? totalDistance / totalTrips : 0;
            var averageSpeed = totalDrivingHours > 0 ? totalDistance / totalDrivingHours : 0;
            var topSpeed = logbooks.Any() ? logbooks.Max(l => l.TopSpeedKmH) : 0;
            var firstTrip = logbooks.Any() ? logbooks.Min(l => l.Start_Date_Time) : (DateTime?)null;
            var lastTrip = logbooks.Any() ? logbooks.Max(l => l.End_Date_Time) : (DateTime?)null;

            // If you want to count achievements, you can fetch them here
            var totalAchievements = user.UserAchievements?.Count ?? 0;

            // Try to get existing statistics
            var stats = await _driverStatisticsRepository.GetByUserIdAsync(userId);
            if (stats == null)
            {
                stats = new DriverStatistics
                {
                    U_Id = userId,
                    User = user
                };
                await _driverStatisticsRepository.AddAsync(stats);
            }

            // Update statistics
            stats.TotalTrips = totalTrips;
            stats.TotalDistanceKm = totalDistance;
            stats.AverageDistancePerTripKm = averageDistance;
            stats.TotalDrivingHours = totalDrivingHours;
            stats.AverageSpeedKmH = averageSpeed;
            stats.TopSpeedKmH = topSpeed;
            stats.FirstTripDate = firstTrip;
            stats.LastTripDate = lastTrip;
            stats.TotalAchievements = totalAchievements;

            await _driverStatisticsRepository.UpdateAsync(stats);
        }
    }
}