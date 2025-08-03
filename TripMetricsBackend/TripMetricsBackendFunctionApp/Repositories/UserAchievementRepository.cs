using Microsoft.EntityFrameworkCore;

using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Interfaces;

namespace TripMetricsBackendFunctionApp.Repositories
{
    public class UserAchievementRepository : IUserAchievementRepository
    {
        private readonly AppDbContext _context;

        public UserAchievementRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserAchievement> GetByIdsAsync(string userId, int achievementId)
        {
            return await _context.UserAchievements
                .FirstOrDefaultAsync(ua => ua.U_Id == userId && ua.A_Id == achievementId);
        }

        public async Task<IEnumerable<UserAchievement>> GetAllAsync()
        {
            return await _context.UserAchievements.ToListAsync();
        }

        public async Task<IEnumerable<UserAchievement>> GetByUserIdAsync(string userId)
        {
            return await _context.UserAchievements
                .Include(ua => ua.Achievement)
                    .ThenInclude(a => a.Category)
                .Where(ua => ua.U_Id == userId)
                .ToListAsync();
        }

        public async Task AddAsync(UserAchievement userAchievement)
        {
            await _context.UserAchievements.AddAsync(userAchievement);
            await _context.SaveChangesAsync();
        }

        public async Task AddRangeAsync(IEnumerable<UserAchievement> userAchievements)
        {
            await _context.UserAchievements.AddRangeAsync(userAchievements);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(UserAchievement userAchievement)
        {
            _context.UserAchievements.Update(userAchievement);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string userId, int achievementId)
        {
            var userAchievement = await GetByIdsAsync(userId, achievementId);
            if (userAchievement != null)
            {
                _context.UserAchievements.Remove(userAchievement);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> CheckAndCreateAllUserAchievementsAsync()
        {
            var users = await _context.Users.ToListAsync();
            var achievements = await _context.Achievements.ToListAsync();
            var userAchievements = await _context.UserAchievements.ToListAsync();

            var now = DateOnly.FromDateTime(DateTime.Today);
            int createdCount = 0;

            var userAchievementDict = userAchievements
                .GroupBy(ua => ua.U_Id)
                .ToDictionary(g => g.Key, g => g.ToDictionary(ua => ua.A_Id, ua => ua));

            var newUserAchievements = new List<UserAchievement>();

            foreach (var user in users)
            {
                userAchievementDict.TryGetValue(user.U_Id, out var userAchDict);
                userAchDict ??= new Dictionary<int, UserAchievement>();

                foreach (var achievement in achievements)
                {
                    if (now < achievement.AchievementStartDate || now > achievement.AchievementExpirationDate)
                        continue;

                    if (!userAchDict.ContainsKey(achievement.A_Id))
                    {
                        var newUserAchievement = new UserAchievement
                        {
                            U_Id = user.U_Id,
                            A_Id = achievement.A_Id,
                            AchievementPercentage = 0,
                            IsDone = false,
                            IsLocked = false
                        };
                        newUserAchievements.Add(newUserAchievement);
                        createdCount++;
                    }
                }
            }

            if (newUserAchievements.Count > 0)
            {
                await _context.UserAchievements.AddRangeAsync(newUserAchievements);
                await _context.SaveChangesAsync();
            }

            return createdCount;
        }

        public async Task<int> CheckAndCreateUserAchievementsAsync(string userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.U_Id == userId);
            if (user == null)
                return 0;

            var achievements = await _context.Achievements.ToListAsync();
            var userAchievements = await _context.UserAchievements
                .Where(ua => ua.U_Id == userId)
                .ToListAsync();

            var now = DateOnly.FromDateTime(DateTime.Today);
            int createdCount = 0;

            var userAchDict = userAchievements.ToDictionary(ua => ua.A_Id, ua => ua);
            var newUserAchievements = new List<UserAchievement>();

            foreach (var achievement in achievements)
            {
                if (now < achievement.AchievementStartDate || now > achievement.AchievementExpirationDate)
                    continue;

                if (!userAchDict.ContainsKey(achievement.A_Id))
                {
                    var newUserAchievement = new UserAchievement
                    {
                        U_Id = user.U_Id,
                        A_Id = achievement.A_Id,
                        AchievementPercentage = 0,
                        IsDone = false,
                        IsLocked = false
                    };
                    newUserAchievements.Add(newUserAchievement);
                    createdCount++;
                }
            }

            if (newUserAchievements.Count > 0)
            {
                await _context.UserAchievements.AddRangeAsync(newUserAchievements);
                await _context.SaveChangesAsync();
            }

            return createdCount;
        }

        public async Task UpdateUserAchievementsProgressAsync(string userId)
        {
            var userAchievements = await _context.UserAchievements
                .Include(ua => ua.Achievement)
                .Where(ua => ua.U_Id == userId)
                .ToListAsync();

            var now = DateOnly.FromDateTime(DateTime.UtcNow);

            // Get all logbooks for this user
            var logbooks = await _context.DriverLogbooks
                .Where(dl => dl.U_Id == userId)
                .ToListAsync();

            foreach (var ua in userAchievements)
            {
                var achievement = ua.Achievement;

                // Lock achievement if expired
                if (now > achievement.AchievementExpirationDate)
                {
                    ua.IsLocked = true;
                    _context.UserAchievements.Update(ua);
                    continue;
                }

                // Only process active achievements and not locked ones
                if (ua.IsLocked || now < achievement.AchievementStartDate)
                    continue;

                double progress = 0.0;
                int criteriaCount = 0;
                double percentSum = 0.0;

                // Trip count
                if (achievement.RequiredTripCount > 0)
                {
                    double pct = Math.Min(1.0, (double)logbooks.Count / achievement.RequiredTripCount);
                    percentSum += pct;
                    criteriaCount++;
                }

                // Distance
                if (achievement.RequiredDistanceKm > 0)
                {
                    double pct = Math.Min(1.0, logbooks.Sum(l => l.DistanceKm) / achievement.RequiredDistanceKm);
                    percentSum += pct;
                    criteriaCount++;
                }

                // Top speed
                if (achievement.RequiredTopSpeedKmH > 0)
                {
                    double maxSpeed = logbooks.Any() ? logbooks.Max(l => l.TopSpeedKmH) : 0;
                    double pct = Math.Min(1.0, maxSpeed / achievement.RequiredTopSpeedKmH);
                    percentSum += pct;
                    criteriaCount++;
                }

                // Average speed
                if (achievement.RequiredAverageSpeedKmH > 0)
                {
                    double avgSpeed = logbooks.Any() ? logbooks.Average(l => l.DistanceKm / (l.End_Date_Time - l.Start_Date_Time).TotalHours) : 0;
                    double pct = Math.Min(1.0, avgSpeed / achievement.RequiredAverageSpeedKmH);
                    percentSum += pct;
                    criteriaCount++;
                }

                // Consecutive days
                if (achievement.RequiredConsecutiveDays > 0)
                {
                    var days = logbooks
                        .Select(l => DateOnly.FromDateTime(l.Start_Date_Time))
                        .Distinct()
                        .OrderBy(d => d)
                        .ToList();

                    int maxStreak = 0, currentStreak = 1;
                    for (int i = 1; i < days.Count; i++)
                    {
                        if (days[i] == days[i - 1].AddDays(1))
                            currentStreak++;
                        else
                            currentStreak = 1;
                        if (currentStreak > maxStreak)
                            maxStreak = currentStreak;
                    }
                    if (days.Count > 0 && maxStreak == 0) maxStreak = 1;
                    double pct = Math.Min(1.0, (double)maxStreak / achievement.RequiredConsecutiveDays);
                    percentSum += pct;
                    criteriaCount++;
                }

                // Drive duration
                if (achievement.RequiredDriveDuration > TimeOnly.MinValue)
                {
                    double totalMinutes = logbooks.Sum(l => (l.End_Date_Time - l.Start_Date_Time).TotalMinutes);
                    double requiredMinutes = achievement.RequiredDriveDuration.ToTimeSpan().TotalMinutes;
                    double pct = Math.Min(1.0, totalMinutes / requiredMinutes);
                    percentSum += pct;
                    criteriaCount++;
                }

                // Time of day
                if (achievement.RequiredTimeOfDay != RequiredTimeOfDay.None)
                {
                    // Example: Morning = 6-12, Afternoon = 12-18, Evening = 18-22, Night = 22-6
                    bool IsInTimeOfDay(DateTime dt, RequiredTimeOfDay tod)
                    {
                        var hour = dt.Hour;
                        return tod switch
                        {
                            RequiredTimeOfDay.Morning => hour >= 6 && hour < 12,
                            RequiredTimeOfDay.Afternoon => hour >= 12 && hour < 18,
                            RequiredTimeOfDay.Evening => hour >= 18 && hour < 22,
                            RequiredTimeOfDay.Night => hour >= 22 || hour < 6,
                            _ => false
                        };
                    }
                    int count = logbooks.Count(l => IsInTimeOfDay(l.Start_Date_Time, achievement.RequiredTimeOfDay));
                    double pct = Math.Min(1.0, (double)count / (achievement.RequiredTripCount > 0 ? achievement.RequiredTripCount : 1));
                    percentSum += pct;
                    criteriaCount++;
                }

                // Final percentage: average of all criteria
                if (criteriaCount > 0)
                    progress = percentSum / criteriaCount;

                // Clamp to 100%
                ua.AchievementPercentage = Math.Min(100.0, Math.Round(progress * 100, 2));

                // Lock and mark as done if 100%
                if (ua.AchievementPercentage >= 100.0)
                {
                    ua.AchievementPercentage = 100.0;
                    ua.IsDone = true;
                    ua.IsLocked = true;
                }
                else
                {
                    ua.IsDone = false;
                    ua.IsLocked = false;
                }

                _context.UserAchievements.Update(ua);
            }

            await _context.SaveChangesAsync();
        }

        public async Task LockExpiredUserAchievementsAsync()
        {
            var now = DateOnly.FromDateTime(DateTime.UtcNow);
            var expiredUserAchievements = await _context.UserAchievements
                .Include(ua => ua.Achievement)
                .Where(ua => !ua.IsLocked && now > ua.Achievement.AchievementExpirationDate)
                .ToListAsync();

            foreach (var ua in expiredUserAchievements)
            {
                ua.IsLocked = true;
                _context.UserAchievements.Update(ua);
            }

            if (expiredUserAchievements.Count > 0)
                await _context.SaveChangesAsync();
        }
    }
}