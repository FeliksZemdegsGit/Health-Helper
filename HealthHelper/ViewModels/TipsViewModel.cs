using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthHelper.Models;
using HealthHelper.Navigation;
using HealthHelper.Services.Contracts;

namespace HealthHelper.ViewModels;

public partial class TipsViewModel : ViewModelBase
{
    private readonly IHealthInsightsService _healthInsightsService;
    private readonly INavigationService _navigationService;
    private readonly Func<HealthTipsViewModel> _healthTipsViewModelFactory;

    [ObservableProperty] private HealthTip _currentTip = null!;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private bool _isFavorited;

    public TipsViewModel(
        IHealthInsightsService healthInsightsService,
        INavigationService navigationService,
        Func<HealthTipsViewModel> healthTipsViewModelFactory)
        : base(healthInsightsService)
    {
        _healthInsightsService = healthInsightsService;
        _navigationService = navigationService;
        _healthTipsViewModelFactory = healthTipsViewModelFactory;

        // 监听导航变化，每次页面变动时重新加载小贴士
        _navigationService.CurrentViewModelChanged += OnCurrentViewModelChanged;

        // 异步加载小贴士
        Task.Run(() => LoadRandomTipAsync());
    }

    private void OnCurrentViewModelChanged(object? sender, EventArgs e)
    {
        // 页面变动时从所有小贴士中随机选择（不优先收藏）
        Task.Run(() => LoadRandomTipFromAllAsync());
    }

    private async Task LoadRandomTipAsync()
    {
        try
        {
            IsLoading = true;
            var tip = await _healthInsightsService.GetRandomHealthTipAsync();
            CurrentTip = tip;
            await UpdateFavoriteStatusAsync();
        }
        catch (Exception ex)
        {
            // 如果加载失败，使用默认小贴士
            CurrentTip = new HealthTip(
                1,
                "保持健康的生活方式",
                "规律作息、多喝水、适量运动是保持身体健康的基础。",
                "general",
                DateTimeOffset.Now);
            IsFavorited = false;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadRandomTipFromAllAsync()
    {
        try
        {
            IsLoading = true;
            var tip = await _healthInsightsService.GetRandomHealthTipFromAllAsync();
            CurrentTip = tip;
            await UpdateFavoriteStatusAsync();
        }
        catch (Exception ex)
        {
            // 如果加载失败，使用默认小贴士
            CurrentTip = new HealthTip(
                1,
                "保持健康的生活方式",
                "规律作息、多喝水、适量运动是保持身体健康的基础。",
                "general",
                DateTimeOffset.Now);
            IsFavorited = false;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task UpdateFavoriteStatusAsync()
    {
        if (CurrentTip != null)
        {
            try
            {
                IsFavorited = await _healthInsightsService.IsTipFavoritedAsync(CurrentTip.Id);
            }
            catch (Exception ex)
            {
                IsFavorited = false;
                Console.WriteLine($"检查收藏状态失败: {ex.Message}");
            }
        }
        else
        {
            IsFavorited = false;
        }
    }

    [RelayCommand]
    private async Task ChangeTipAsync()
    {
        await LoadRandomTipFromAllAsync();
    }

    [RelayCommand]
    private async Task ToggleFavoriteAsync()
    {
        if (CurrentTip == null) return;

        try
        {
            await _healthInsightsService.ToggleFavoriteAsync(CurrentTip.Id);
            IsFavorited = await _healthInsightsService.IsTipFavoritedAsync(CurrentTip.Id);
        }
        catch (Exception ex)
        {
            // 处理错误，但不中断用户操作
            Console.WriteLine($"收藏操作失败: {ex.Message}");
        }
    }

    [RelayCommand]
    private void ViewAllTips()
    {
        var healthTipsViewModel = _healthTipsViewModelFactory();
        _navigationService.Navigate(healthTipsViewModel);
    }
}
