using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using HealthHelper.Services.Contracts;

namespace HealthHelper.ViewModels;

public partial class ViewModelBase : ObservableObject
{
    protected readonly IHealthInsightsService? _healthInsightsService;

    [ObservableProperty]
    private string _checkInStatusMessage = "正在加载打卡状态...";

    protected ViewModelBase()
    {
    }

    protected ViewModelBase(IHealthInsightsService healthInsightsService)
    {
        _healthInsightsService = healthInsightsService;
        _ = InitializeCheckInStatusAsync();
    }

    private async Task InitializeCheckInStatusAsync()
    {
        if (_healthInsightsService is null) return;

        try
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var todayCheckedIn = await _healthInsightsService.IsDateCheckedInAsync(today);
            var checkInStats = await _healthInsightsService.GetCheckInStatsAsync();

            var todayStatus = todayCheckedIn ? "今日已打卡" : "今日未打卡";
            CheckInStatusMessage = $"{todayStatus}，共打卡 {checkInStats.TotalCheckInDays} 天，已连续打卡 {checkInStats.CurrentStreakDays} 天";
        }
        catch (Exception ex)
        {
            CheckInStatusMessage = $"获取打卡状态失败：{ex.Message}";
        }
    }

    public async Task RefreshCheckInStatusAsync()
    {
        await InitializeCheckInStatusAsync();
    }
}