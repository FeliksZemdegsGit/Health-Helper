using System;

namespace HealthHelper.Models;

public record CheckInRecord(
    DateOnly Date,
    bool IsCompleted,
    bool SleepGoalMet,
    bool HydrationGoalMet,
    bool ActivityGoalMet);

public record CheckInStats(
    int TotalCheckInDays,
    int CurrentStreakDays);
