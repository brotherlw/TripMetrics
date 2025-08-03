using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using TripMetricsBackendFunctionApp.Interfaces;

namespace TripMetricsBackendFunctionApp.Functions
{
    public class DriverStatisticsFunction
    {
        private readonly IDriverStatisticsRepository _driverStatisticsRepository;

        public DriverStatisticsFunction(IDriverStatisticsRepository driverStatisticsRepository)
        {
            _driverStatisticsRepository = driverStatisticsRepository;
        }

        [Function("GetDriverStatisticsByUserId")]
        public async Task<HttpResponseData> GetDriverStatisticsByUserId(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "driverstatistics/{userId}")] HttpRequestData req,
            string userId)
        {
            var stats = await _driverStatisticsRepository.GetByUserIdAsync(userId);
            if (stats == null)
            {
                var notFound = req.CreateResponse(HttpStatusCode.NotFound);
                await notFound.WriteStringAsync("Driver statistics not found.");
                return notFound;
            }

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(stats);
            return response;
        }

        [Function("GetAllDriverStatistics")]
        public async Task<HttpResponseData> GetAllDriverStatistics(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "driverstatistics")] HttpRequestData req)
        {
            var statsList = await _driverStatisticsRepository.GetAllAsync();
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(statsList);
            return response;
        }
    }
}
