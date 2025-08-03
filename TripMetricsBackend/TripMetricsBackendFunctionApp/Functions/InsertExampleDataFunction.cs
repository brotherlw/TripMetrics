using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.EntityFrameworkCore;
using System.Net;

using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Interfaces;

namespace TripMetricsBackendFunctionApp.Functions
{
    public class InsertExampleDataFunction
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IAchievementRepository _achievementRepository;
        private readonly IRecurringAchievementRepository _recurringAchievementRepository;
        private readonly AppDbContext _dbContext;

        public InsertExampleDataFunction(
            ICategoryRepository categoryRepository,
            IAchievementRepository achievementRepository,
            IRecurringAchievementRepository recurringAchievementRepository,
            AppDbContext dbContext)
        {
            _categoryRepository = categoryRepository;
            _achievementRepository = achievementRepository;
            _recurringAchievementRepository = recurringAchievementRepository;
            _dbContext = dbContext;
        }

        [Function("InsertExampleData")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "insert-example-data")] HttpRequestData req)
        {
            await InsertAllExampleDataIfNotExistsAsync();
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync("Example data inserted if not already present.");
            return response;
        }

        public async Task InsertAllExampleDataIfNotExistsAsync()
        {
            var data = new ExampleData();

            // Insert Categories if not present
            var existingCategories = (await _categoryRepository.GetAllAsync()).ToList();
            var missingCategories = data.Categories
                .Where(ec => !existingCategories.Any(c => c.C_Id == ec.C_Id))
                .ToList();
            if (missingCategories.Any())
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync();
                await _dbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Categories] ON");
                await _dbContext.Categories.AddRangeAsync(missingCategories);
                await _dbContext.SaveChangesAsync();
                await _dbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Categories] OFF");
                await transaction.CommitAsync();
            }

            // Insert Achievements if not present
            var existingAchievements = (await _achievementRepository.GetAllAsync()).ToList();
            var missingAchievements = data.Achievements
                .Where(ea => !existingAchievements.Any(a => a.A_Id == ea.A_Id))
                .ToList();
            if (missingAchievements.Any())
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync();
                await _dbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Achievements] ON");
                await _dbContext.Achievements.AddRangeAsync(missingAchievements);
                await _dbContext.SaveChangesAsync();
                await _dbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Achievements] OFF");
                await transaction.CommitAsync();
            }

            // Insert RecurringAchievements if not present
            var existingRecurring = (await _recurringAchievementRepository.GetAllAsync()).ToList();
            var missingRecurring = data.RecurringAchievements
                .Where(er => !existingRecurring.Any(r => r.RA_Id == er.RA_Id))
                .ToList();
            if (missingRecurring.Any())
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync();
                await _dbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [RecurringAchievements] ON");
                await _dbContext.RecurringAchievements.AddRangeAsync(missingRecurring);
                await _dbContext.SaveChangesAsync();
                await _dbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [RecurringAchievements] OFF");
                await transaction.CommitAsync();
            }
        }

        private class ExampleData
        {
            public List<Category> Categories { get; } = new()
            {
                new Category { C_Id = 1, Description = "MilestoneAchievements" },
                new Category { C_Id = 2, Description = "DistanceMilestones" },
                new Category { C_Id = 3, Description = "SpeedChallenges" },
                new Category { C_Id = 5, Description = "EcoDriving" },
                new Category { C_Id = 6, Description = "TimeOfDayMasters" },
                new Category { C_Id = 7, Description = "TripFrequency" },
                new Category { C_Id = 8, Description = "DailyStreaks" },
                new Category { C_Id = 9, Description = "WeekendWarriors" },
                new Category { C_Id = 10, Description = "SpecialEventAchievements" }
            };

            public List<Achievement> Achievements { get; } = new()
            {
                // Category 2: DistanceMilestones
                new Achievement {
                    A_Id = 2,
                    Name = "First 100KM",
                    Description = "Drive a total of 100 kilometers.",
                    AchievementStartDate = new DateOnly(2025, 1, 1),
                    AchievementExpirationDate = new DateOnly(2099, 12, 31),
                    RequiredDistanceKm = 100,
                    Category_Id = 2
                },

                // Category 3: SpeedChallenges
                new Achievement {
                    A_Id = 3,
                    Name = "Small Speed Demon",
                    Description = "Reach a top speed of 120 km/h.",
                    AchievementStartDate = new DateOnly(2025, 1, 1),
                    AchievementExpirationDate = new DateOnly(2099, 12, 31),
                    RequiredTopSpeedKmH = 120,
                    Category_Id = 3
                },

                new Achievement {
                    A_Id = 4,
                    Name = "Mid Speed Demon",
                    Description = "Reach a top speed of 180 km/h.",
                    RequiredTopSpeedKmH = 180,
                    Category_Id = 3
                },

                // Category 6: TimeOfDayMasters
                new Achievement {
                    A_Id = 6,
                    Name = "Morning Hustler",
                    Description = "Drive at least 30 minutes every morning for 3 days in a row.",
                    AchievementStartDate = new DateOnly(2025, 1, 1),
                    AchievementExpirationDate = new DateOnly(2099, 12, 31),
                    RequiredConsecutiveDays = 3,
                    RequiredDriveDuration = new TimeOnly(0, 30),
                    RequiredTimeOfDay = RequiredTimeOfDay.Morning,
                    Category_Id = 6
                },

                // Category 7: TripFrequency
                new Achievement {
                    A_Id = 7,
                    Name = "Daily Driver",
                    Description = "Take a trip every day for a full week.",
                    AchievementStartDate = new DateOnly(2025, 1, 1),
                    AchievementExpirationDate = new DateOnly(2099, 12, 31),
                    RequiredConsecutiveDays = 7,
                    Category_Id = 7
                },

                // Category 8: DailyStreaks
                new Achievement {
                    A_Id = 8,
                    Name = "Ten Day Streak",
                    Description = "Drive every day for 10 days straight.",
                    AchievementStartDate = new DateOnly(2025, 1, 1),
                    AchievementExpirationDate = new DateOnly(2099, 12, 31),
                    RequiredConsecutiveDays = 10,
                    Category_Id = 8
                },

                // Category 9: WeekendWarriors
                new Achievement {
                    A_Id = 9,
                    Name = "Weekend Driver",
                    Description = "Take trips on both Saturday and Sunday for 4 consecutive weekends.",
                    AchievementStartDate = new DateOnly(2025, 1, 1),
                    AchievementExpirationDate = new DateOnly(2099, 12, 31),
                    RequiredTripCount = 8,
                    RequiredConsecutiveDays = 0, // Custom logic for weekends
                    Category_Id = 9
                },

                // Category 10: SpecialEventAchievements
                new Achievement {
                    A_Id = 10,
                    Name = "New Year's Drive",
                    Description = "Take a trip on January 1st.",
                    AchievementStartDate = new DateOnly(2025, 1, 1),
                    AchievementExpirationDate = new DateOnly(2025, 1, 1),
                    RequiredTripCount = 1,
                    Category_Id = 10
                },
                new Achievement {
                    A_Id = 11,
                    Name = "First Ride",
                    Description = "Save your first trip.",
                    AchievementStartDate = new DateOnly(2025, 1, 1),
                    AchievementExpirationDate = new DateOnly(2099, 12, 31),
                    RequiredTripCount = 1,
                    Category_Id = 1
                },
                new Achievement {
                    A_Id = 12,
                    Name = "10 Rides Completed",
                    Description = "Successfully save 10 trips.",
                    AchievementStartDate = new DateOnly(2025, 1, 1),
                    AchievementExpirationDate = new DateOnly(2099, 12, 31),
                    RequiredTripCount = 10,
                    Category_Id = 1
                },
                new Achievement {
                    A_Id = 13,
                    Name = "100 Rides Completed",
                    Description = "Hit 100 saved trips!",
                    AchievementStartDate = new DateOnly(2025, 1, 1),
                    AchievementExpirationDate = new DateOnly(2099, 12, 31),
                    RequiredTripCount = 100,
                    Category_Id = 1
                },
                new Achievement {
                    A_Id = 14,
                    Name = "1000 Rides Completed",
                    Description = "An incredible 1000 trips saved!",
                    AchievementStartDate = new DateOnly(2025, 1, 1),
                    AchievementExpirationDate = new DateOnly(2099, 12, 31),
                    RequiredTripCount = 1000,
                    Category_Id = 1
                },

                new Achievement {
                    A_Id = 15,
                    Name = "Big Speed Demon",
                    Description = "Reach a top speed of 220 km/h.",
                    RequiredTopSpeedKmH = 120,
                    Category_Id = 3
                },
                new Achievement {
                    A_Id = 101,
                    Name = "Weekly 100 km Rider",
                    Description = "Drive at least 100 km every week.",
                    RequiredDistanceKm = 100,
                    Category_Id = 2
                },
                new Achievement {
                    A_Id = 102,
                    Name = "Monthly 500 km Explorer",
                    Description = "Drive at least 500 km every month.",
                    RequiredDistanceKm = 500,
                    Category_Id = 2
                },
                new Achievement {
                    A_Id = 201,
                    Name = "Weekly Speed Demon",
                    Description = "Hit at least 120 km/h top speed once a week.",
                    RequiredTopSpeedKmH = 120,
                    Category_Id = 3
                },
                new Achievement {
                    A_Id = 202,
                    Name = "Monthly Speedster",
                    Description = "Achieve top speed above 140 km/h once a month.",
                    RequiredTopSpeedKmH = 140,
                    Category_Id = 3
                },
                new Achievement {
                    A_Id = 301,
                    Name = "Weekly Frequent Driver",
                    Description = "Complete at least 5 trips every week.",
                    RequiredTripCount = 5,
                    Category_Id = 7
                },
                new Achievement {
                    A_Id = 302,
                    Name = "Monthly Trip Master",
                    Description = "Complete 20 trips every month.",
                    RequiredTripCount = 20,
                    Category_Id = 7
                },
                new Achievement {
                    A_Id = 401,
                    Name = "Night Owl Driver",
                    Description = "Drive at night at least 3 times per week.",
                    RequiredTripCount = 3,
                    RequiredTimeOfDay = RequiredTimeOfDay.Night,
                    Category_Id = 6
                },
                new Achievement {
                    A_Id = 403,
                    Name = "Morning Rush Master",
                    Description = "Complete a trip every weekday morning for a week.",
                    RequiredTripCount = 5,
                    RequiredTimeOfDay = RequiredTimeOfDay.Morning,
                    Category_Id = 6
                },
                new Achievement {
                    A_Id = 405,
                    Name = "Holiday Traveler",
                    Description = "Drive 1000 km every holiday season.",
                    RequiredDistanceKm = 100,
                    Category_Id = 10
                },
                new Achievement {
                    A_Id = 10001,
                    Name = "Around the World",
                    Description = "Drive a total of 40,075 kilometers — that's the Earth's circumference!",
                    AchievementStartDate = new DateOnly(2025, 1, 1),
                    AchievementExpirationDate = new DateOnly(2099, 12, 31),
                    RequiredDistanceKm = 40075,
                    Category_Id = 2
                },
                new Achievement {
                    A_Id = 10002,
                    Name = "Lunar Mission",
                    Description = "Reach the Moon! Drive a cumulative 384,400 km.",
                    AchievementStartDate = new DateOnly(2025, 1, 1),
                    AchievementExpirationDate = new DateOnly(2099, 12, 31),
                    RequiredDistanceKm = 384400,
                    Category_Id = 2
                },
                new Achievement {
                    A_Id = 10006,
                    Name = "First Night Ride",
                    Description = "Complete your first trip during night time.",
                    AchievementStartDate = new DateOnly(2025, 1, 1),
                    AchievementExpirationDate = new DateOnly(2099, 12, 31),
                    RequiredTripCount = 1,
                    RequiredTimeOfDay = RequiredTimeOfDay.Night,
                    Category_Id = 6
                },
            };

            public List<RecurringAchievement> RecurringAchievements { get; } = new()
            {
                // --- Distance-based ---
                new RecurringAchievement
                {
                    RA_Id = 1,
                    Achievement_Id = 101, // Reference to an existing Achievement
                    StartDate = DateOnly.Parse("2025-01-01"),
                    EndDate = DateOnly.Parse("2030-01-01"),
                    Recurrence = RecurrenceType.Weekly,
                    NextOccurrence = DateOnly.Parse("2025-05-26")
                },
                new RecurringAchievement
                {
                    RA_Id = 2,
                    Achievement_Id = 102, // Reference to an existing Achievement
                    StartDate = DateOnly.Parse("2025-01-01"),
                    EndDate = DateOnly.Parse("2030-01-01"),
                    Recurrence = RecurrenceType.Monthly,
                    NextOccurrence = DateOnly.Parse("2025-06-01")
                },
                // --- TopSpeed-based ---
                new RecurringAchievement
                {
                    RA_Id = 4,
                    Achievement_Id = 201, // Reference to an existing Achievement
                    StartDate = DateOnly.Parse("2025-01-01"),
                    EndDate = DateOnly.Parse("2030-01-01"),
                    Recurrence = RecurrenceType.Weekly,
                    NextOccurrence = DateOnly.Parse("2025-05-26")
                },
                new RecurringAchievement
                {
                    RA_Id = 5,
                    Achievement_Id = 202, // Reference to an existing Achievement
                    StartDate = DateOnly.Parse("2025-01-01"),
                    EndDate = DateOnly.Parse("2030-01-01"),
                    Recurrence = RecurrenceType.Monthly,
                    NextOccurrence = DateOnly.Parse("2025-06-01")
                },
                // --- TripCount-based ---
                new RecurringAchievement
                {
                    RA_Id = 7,
                    Achievement_Id = 301, // Reference to an existing Achievement
                    StartDate = DateOnly.Parse("2025-01-01"),
                    EndDate = DateOnly.Parse("2030-01-01"),
                    Recurrence = RecurrenceType.Weekly,
                    NextOccurrence = DateOnly.Parse("2025-05-26")
                },
                new RecurringAchievement
                {
                    RA_Id = 8,
                    Achievement_Id = 302, // Reference to an existing Achievement
                    StartDate = DateOnly.Parse("2025-01-01"),
                    EndDate = DateOnly.Parse("2030-01-01"),
                    Recurrence = RecurrenceType.Monthly,
                    NextOccurrence = DateOnly.Parse("2025-06-01")
                },
                // --- Creative ---
                new RecurringAchievement
                {
                    RA_Id = 10,
                    Achievement_Id = 401, // Reference to an existing Achievement
                    StartDate = DateOnly.Parse("2025-01-01"),
                    EndDate = DateOnly.Parse("2030-01-01"),
                    Recurrence = RecurrenceType.Weekly,
                    NextOccurrence = DateOnly.Parse("2025-05-26")
                },
                new RecurringAchievement
                {
                    RA_Id = 12,
                    Achievement_Id = 403, // Reference to an existing Achievement
                    StartDate = DateOnly.Parse("2025-01-01"),
                    EndDate = DateOnly.Parse("2030-01-01"),
                    Recurrence = RecurrenceType.Weekly,
                    NextOccurrence = DateOnly.Parse("2025-05-26")
                },
                new RecurringAchievement
                {
                    RA_Id = 14,
                    Achievement_Id = 405, // Reference to an existing Achievement
                    StartDate = DateOnly.Parse("2025-12-20"),
                    EndDate = DateOnly.Parse("2026-01-10"),
                    Recurrence = RecurrenceType.Yearly,
                    NextOccurrence = DateOnly.Parse("2025-12-20")
                },
            };
        }
    }
}
