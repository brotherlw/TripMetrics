using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;
using TripMetricsBackendFunctionApp.Interfaces;
using TripMetricsBackendFunctionApp.Models;

namespace TripMetricsBackendFunctionApp.Functions
{
    public class UserAchievementFunction
    {
        private readonly IUserAchievementRepository _userAchievementRepository;

        public UserAchievementFunction(IUserAchievementRepository userAchievementRepository)
        {
            _userAchievementRepository = userAchievementRepository;
        }

        [Function("GetUserAchievements")]
        public async Task<HttpResponseData> GetUserAchievements(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "userachievements/{userId}")] HttpRequestData req,
            string userId)
        {
            var userAchievements = await _userAchievementRepository.GetByUserIdAsync(userId);

            var result = userAchievements.Select(ua => new UserAchievementDto
            {
                A_Id = ua.A_Id,
                AchievementName = ua.Achievement?.Name,
                AchievementDescription = ua.Achievement?.Description,
                AchievementPercentage = ua.AchievementPercentage,
                CategoryId = ua.Achievement.Category.C_Id,
                CategoryDescription = ua.Achievement?.Category?.Description
            }).ToList();

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(result);
            return response;
        }

        private class UserAchievementDto
        {
            public int A_Id { get; set; }
            public string AchievementName { get; set; }
            public string AchievementDescription { get; set; }
            public double AchievementPercentage { get; set; }
            public int CategoryId { get; set; }
            public string CategoryDescription { get; set; }
        }
    }
}
