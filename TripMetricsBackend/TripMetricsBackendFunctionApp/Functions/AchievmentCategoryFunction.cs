using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Interfaces;

namespace TripMetricsBackendFunctionApp.Functions
{
    public class AchievementCategoryFunction
    {
        private readonly IAchievementRepository _achievementRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ILogger<AchievementCategoryFunction> _logger;

        public AchievementCategoryFunction(
            IAchievementRepository achievementRepository,
            ICategoryRepository categorieRepository,
            ILogger<AchievementCategoryFunction> logger)
        {
            _achievementRepository = achievementRepository;
            _categoryRepository = categorieRepository;
            _logger = logger;
        }

        // GET /api/achievements
        [Function("GetAllAchievements")]
        public async Task<HttpResponseData> GetAllAchievements(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "achievements")] HttpRequestData req)
        {
            var achievements = await _achievementRepository.GetAllAsync();
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(achievements);
            return response;
        }

        // GET /api/categories
        [Function("GetAllCategories")]
        public async Task<HttpResponseData> GetAllCategories(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "categories")] HttpRequestData req)
        {
            var categories = await _categoryRepository.GetAllAsync();
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(categories);
            return response;
        }

        // GET /api/achievements/category/{categoryId}
        [Function("GetAchievementsByCategory")]
        public async Task<HttpResponseData> GetAchievementsByCategory(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "achievements/category/{categoryId:int}")] HttpRequestData req,
            int categoryId)
        {
            var achievements = await _achievementRepository.GetByCategoryIdAsync(categoryId);
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(achievements);
            return response;
        }

        // POST /api/achievements
        [Function("AddAchievement")]
        public async Task<HttpResponseData> AddAchievement(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "achievements")] HttpRequestData req)
        {
            AddAchievementRequest input;
            string requestBody;
            try
            {
                requestBody = await req.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(requestBody))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Request body is empty.");
                    return badResponse;
                }
                input = JsonSerializer.Deserialize<AddAchievementRequest>(requestBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Malformed JSON in AddAchievement.");
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Malformed JSON.");
                return badResponse;
            }

            if (input == null ||
                string.IsNullOrWhiteSpace(input.Name) ||
                string.IsNullOrWhiteSpace(input.Description) ||
                string.IsNullOrWhiteSpace(input.CategoryDescription) ||
                input.AchievementStartDate == default ||
                input.AchievementExpirationDate == default)
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Invalid achievement data. Required fields are missing or invalid.");
                return badResponse;
            }

            // Prevent duplicate achievement names
            var existing = await _achievementRepository.GetByNameAsync(input.Name);
            if (existing != null)
            {
                var conflict = req.CreateResponse(HttpStatusCode.Conflict);
                await conflict.WriteStringAsync("Achievement with this name already exists.");
                return conflict;
            }

            // Efficient category lookup
            var categorie = await _categoryRepository.GetByDescriptionAsync(input.CategoryDescription);
            if (categorie == null)
            {
                var notFound = req.CreateResponse(HttpStatusCode.BadRequest);
                await notFound.WriteStringAsync("Category not found.");
                return notFound;
            }

            var achievement = new Achievement
            {
                Name = input.Name,
                Description = input.Description,
                AchievementStartDate = input.AchievementStartDate,
                AchievementExpirationDate = input.AchievementExpirationDate,
                RequiredTripCount = input.RequiredTripCount,
                RequiredConsecutiveDays = input.RequiredConsecutiveDays,
                RequiredDistanceKm = input.RequiredDistanceKm,
                RequiredDriveDuration = input.RequiredDriveDuration,
                Daytime_ToDriveIn_Start = input.Daytime_ToDriveIn_Start,
                Daytime_ToDriveIn_End = input.Daytime_ToDriveIn_End,
                RequiredTopSpeedKmH = input.RequiredTopSpeedKmH,
                RequiredAverageSpeedKmH = input.RequiredAverageSpeedKmH,
                RequiredTimeOfDay = input.RequiredTimeOfDay,
                Category_Id = categorie.C_Id,
                Category = categorie
                // UserAchievements is not set here, as it is managed elsewhere
            };

            await _achievementRepository.AddAsync(achievement);

            var response = req.CreateResponse(HttpStatusCode.Created);
            await response.WriteAsJsonAsync(achievement);
            return response;
        }

        // POST /api/categories
        [Function("AddCategory")]
        public async Task<HttpResponseData> AddCategory(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "categories")] HttpRequestData req)
        {
            string input;
            string requestBody;
            try
            {
                requestBody = await req.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(requestBody))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Request body is empty.");
                    return badResponse;
                }
                input = JsonSerializer.Deserialize<string>(requestBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Malformed JSON in AddCategory.");
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Malformed JSON.");
                return badResponse;
            }

            if (input == null || string.IsNullOrWhiteSpace(input))
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Invalid category data.");
                return badResponse;
            }

            // Prevent duplicate categories
            var existingCategorie = await _categoryRepository.GetByDescriptionAsync(input);
            if (existingCategorie != null)
            {
                var conflict = req.CreateResponse(HttpStatusCode.Conflict);
                await conflict.WriteStringAsync("Category already exists.");
                return conflict;
            }

            var categorie = new Category
            {
                Description = input
            };

            await _categoryRepository.AddAsync(categorie);

            var response = req.CreateResponse(HttpStatusCode.Created);
            await response.WriteAsJsonAsync(categorie);
            return response;
        }

        // DELETE /api/categories/{id}
        [Function("DeleteCategory")]
        public async Task<HttpResponseData> DeleteCategory(
            [HttpTrigger(AuthorizationLevel.Function, "delete", Route = "categories/{id:int}")] HttpRequestData req,
            int id)
        {
            var categorie = await _categoryRepository.GetByIdAsync(id);
            if (categorie == null)
            {
                var notFound = req.CreateResponse(HttpStatusCode.NotFound);
                await notFound.WriteStringAsync("Category not found.");
                return notFound;
            }

            // Set Category_Id to 0 for all achievements in this category before deleting
            await _achievementRepository.SetCategoryToNullForAchievementsAsync(id);

            await _categoryRepository.DeleteAsync(id);

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync("Category deleted.");
            return response;
        }

        // DELETE /api/achievements/{id}
        [Function("DeleteAchievement")]
        public async Task<HttpResponseData> DeleteAchievement(
            [HttpTrigger(AuthorizationLevel.Function, "delete", Route = "achievements/{id:int}")] HttpRequestData req,
            int id)
        {
            var achievement = await _achievementRepository.GetByIdAsync(id);
            if (achievement == null)
            {
                var notFound = req.CreateResponse(HttpStatusCode.NotFound);
                await notFound.WriteStringAsync("Achievement not found.");
                return notFound;
            }

            await _achievementRepository.DeleteAsync(id);

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync("Achievement deleted.");
            return response;
        }

        private class AddAchievementRequest
        {
            public string Name { get; set; }
            public string Description { get; set; }
            public DateOnly AchievementStartDate { get; set; }
            public DateOnly AchievementExpirationDate { get; set; }
            public int RequiredTripCount { get; set; }
            public int RequiredConsecutiveDays { get; set; }
            public int RequiredDistanceKm { get; set; }
            public TimeOnly RequiredDriveDuration { get; set; }
            public TimeOnly Daytime_ToDriveIn_Start { get; set; }
            public TimeOnly Daytime_ToDriveIn_End { get; set; }
            public double RequiredTopSpeedKmH { get; set; }
            public double RequiredAverageSpeedKmH { get; set; }
            public RequiredTimeOfDay RequiredTimeOfDay { get; set; }
            public string CategoryDescription { get; set; }
            // Category_Id and Category are not needed in the request, as Category is resolved by description
        }
    }
}