using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

using System.Net;

using TripMetricsBackendFunctionApp.Interfaces;
using TripMetricsBackendFunctionApp.Models;

namespace TripMetricsBackendFunctionApp.Functions
{
    public class CheckAchievementsFunction
    {
        private readonly IUserAchievementRepository _userAchievementRepository;
        private readonly IRecurringAchievementRepository _recurringAchievementRepository;
        private readonly IAchievementRepository _achievementRepository;

        public CheckAchievementsFunction(
            IUserAchievementRepository userAchievementRepository,
            IRecurringAchievementRepository recurringAchievementRepository,
            IAchievementRepository achievementRepository)
        {
            _userAchievementRepository = userAchievementRepository;
            _recurringAchievementRepository = recurringAchievementRepository;
            _achievementRepository = achievementRepository;
        }

        [Function("CheckAchievementsOnceADay")]
        public async Task Run(
            [TimerTrigger("0 0 0 * * *")] TimerInfo myTimer,
            FunctionContext context)
        {
            var logger = context.GetLogger("CheckAchievementsOnceADay");
            logger.LogInformation("Timer triggered at: {Time}", DateTime.UtcNow);

            // 1. Handle recurring achievements first
            int recurringCreated = await HandleRecurringAchievementsInternal(logger);
            logger.LogInformation("Created {RecurringCount} new recurring achievements.", recurringCreated);

            // 2. Then assign all user achievements (including any new ones)
            int created = await _userAchievementRepository.CheckAndCreateAllUserAchievementsAsync();
            logger.LogInformation("Created {UserAchievementCount} new user achievements.", created);

            // 3. Lock expired user achievements
            await _userAchievementRepository.LockExpiredUserAchievementsAsync();
            logger.LogInformation("Locked expired user achievements.");
        }

        [Function("CheckUserAchievementsManually")]
        public async Task<HttpResponseData> CheckUserAchievementsManually(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "CheckUserAchievementsManually/{userId}")] HttpRequestData req,
            string userId,
            FunctionContext context)
        {
            var logger = context.GetLogger("CheckAchievementsManually");
            logger.LogInformation("Manual check for user {UserId} at: {Time}", userId, DateTime.UtcNow);

            int created = await _userAchievementRepository.CheckAndCreateUserAchievementsAsync(userId);

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync($"Check complete. Created {created} new user achievements for user {userId}. ");
            return response;
        }

        [Function("CheckAchievementsManually")]
        public async Task<HttpResponseData> CheckAchievementsManually(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "CheckAchievementsManually")] HttpRequestData req,
            string userId,
            FunctionContext context)
        {
            var logger = context.GetLogger("CheckAchievementsManually");
            logger.LogInformation("Manual check at: {Time}", DateTime.UtcNow);

            int recurringCreated = await HandleRecurringAchievementsInternal(logger);
            logger.LogInformation("Created {RecurringCount} new recurring achievements.", recurringCreated);

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync($"Created {recurringCreated} new user achievements.");

            return response;
        }

        private async Task<int> HandleRecurringAchievementsInternal(ILogger logger)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var dueRecurring = await _recurringAchievementRepository.GetDueAsync(today);

            int createdCount = 0;

            foreach (var recurring in dueRecurring)
            {
                var achievement = recurring.Achievement;

                achievement.A_Id = 0; // Reset ID for new achievement
                achievement.AchievementStartDate = today;
                achievement.AchievementExpirationDate = GetNextOccurrence(today, recurring.Recurrence);

                await _achievementRepository.AddAsync(achievement);
                createdCount++;

                // Calculate next occurrence
                recurring.NextOccurrence = GetNextOccurrence(recurring.NextOccurrence, recurring.Recurrence);
                await _recurringAchievementRepository.UpdateAsync(recurring);

                logger?.LogInformation(
                    "Created achievement '{AchievementName}' for recurrence '{Recurrence}' at {StartTime}.",
                    achievement.Name, recurring.Recurrence, achievement.AchievementStartDate
                );
            }

            return createdCount;
        }

        private DateOnly GetNextOccurrence(DateOnly current, RecurrenceType recurrence)
        {
            return recurrence switch
            {
                RecurrenceType.Daily => current.AddDays(1),
                RecurrenceType.Weekly => current.AddDays(7),
                RecurrenceType.Monthly => current.AddMonths(1),
                RecurrenceType.Yearly => current.AddYears(1),
                _ => current
            };
        }
    }
}