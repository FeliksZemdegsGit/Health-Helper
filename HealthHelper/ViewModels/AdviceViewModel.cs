using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthHelper.Models;
using HealthHelper.Navigation;
using HealthHelper.Services.Contracts;

namespace HealthHelper.ViewModels;

public partial class AdviceViewModel : ViewModelBase
{
    private readonly INavigationService _navigationService;
    private readonly IHealthInsightsService _healthInsightsService;

    [ObservableProperty] private string _metadata = string.Empty;
    [ObservableProperty] private string _narrativeSummary = string.Empty;

    public AdviceViewModel(INavigationService navigationService, IHealthInsightsService healthInsightsService)
        : base(healthInsightsService)
    {
        _navigationService = navigationService;
        _healthInsightsService = healthInsightsService;
    }

    public void Load(DailySnapshot snapshot, AdviceBundle bundle)
    {
        NarrativeSummary = bundle.Narrative;
        Metadata = $"记录日期：{snapshot.Date:yyyy年M月d日}";
    }

    [RelayCommand]
    private void GoBack()
    {
        _navigationService.GoBack();
    }
}


