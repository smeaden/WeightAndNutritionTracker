using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using WeightAndNutritionTracker.Core.Interfaces;
using WeightAndNutritionTracker.Core.Models;
using WeightAndNutritionTracker.UI.Commands;
using WeightAndNutritionTracker.UI.Helpers;

namespace WeightAndNutritionTracker.UI.ViewModels;

public class WeightObservationsViewModel : ViewModelBase
{
    private readonly IWeightObservationRepository _repository;
    private readonly int _userId;
    private WeightObservation? _selectedObservation;
    private DateTime _observedDate = DateTime.Today;
    private TimeSpan _observedTime = DateTime.Now.TimeOfDay;
    private decimal _weight;
    private decimal? _bodyFatPercentage;
    private decimal? _totalBodyWaterPercentage;
    private decimal? _musclePercentage;
    private decimal? _boneWeightKg;    
    private int? _basalCalories;
    private decimal? _bmi;
    private string _notes = string.Empty;

    public WeightObservationsViewModel(IWeightObservationRepository repository, int userId)
    {
        _repository = repository;
        _userId = userId;
        
        Observations = new ObservableCollection<WeightObservation>();
        
        AddCommand = new RelayCommand(async () => await AddObservationAsync(), CanAdd);
        UpdateCommand = new RelayCommand(async () => await UpdateObservationAsync(), CanUpdate);
        DeleteCommand = new RelayCommand(async () => await DeleteObservationAsync(), CanDelete);
        RefreshCommand = new RelayCommand(async () => await LoadObservationsAsync());
        
        // Load data on initialization
        _ = LoadObservationsAsync();
    }

    public ObservableCollection<WeightObservation> Observations { get; }

    public WeightObservation? SelectedObservation
    {
        get => _selectedObservation;
        set
        {
            if (SetProperty(ref _selectedObservation, value) && value != null)
            {
                ObservedDate = value.ObservedAt.Date;
                ObservedTime = value.ObservedAt.TimeOfDay;
                Weight = value.Weight;
                BodyFatPercentage = value.BodyFatPercentage;
                TotalBodyWaterPercentage = value.TotalBodyWaterPercentage;
                MusclePercentage = value.MusclePercentage;
                BoneWeightKg = value.BoneWeightKg;
                BasalCalories = value.BasalCalories;
                BMI = value.BMI;
                Notes = value.Notes ?? string.Empty;
            }
        }
    }

    /*
    public DateTime SelectedDate
    {
        get => _selectedDate;
        set => SetProperty(ref _selectedDate, value);
    }
    */

    public DateTime ObservedDate
    {
        get => _observedDate;
        set => SetProperty(ref _observedDate, value);
    }

    public TimeSpan ObservedTime
    {
        get => _observedTime;
        set => SetProperty(ref _observedTime, value);
    }

    public decimal Weight
    {
        get => _weight;
        set
        {
            if (SetProperty(ref _weight, value))
            {
                OnPropertyChanged(nameof(BodyFatKg));
                OnPropertyChanged(nameof(TotalBodyWaterKg));
                OnPropertyChanged(nameof(MuscleKg));
            }
        }
    }

    public decimal? BodyFatPercentage
    {
        get => _bodyFatPercentage;
        set
        {
            if (SetProperty(ref _bodyFatPercentage, value))
            {
                OnPropertyChanged(nameof(BodyFatKg));
            }
        }
    }


    public decimal? TotalBodyWaterPercentage
    {
        get => _totalBodyWaterPercentage;
        set
        {
            if (SetProperty(ref _totalBodyWaterPercentage, value))
            {
                OnPropertyChanged(nameof(TotalBodyWaterKg));
            }
        }
    }

    public decimal? MusclePercentage
    {
        get => _musclePercentage;
        set
        {
            if (SetProperty(ref _musclePercentage, value))
            {
                OnPropertyChanged(nameof(MuscleKg));
            }
        }
    }

    public decimal? BoneWeightKg
    {
        get => _boneWeightKg;
        set => SetProperty(ref _boneWeightKg, value);
    }

    public int? BasalCalories
    {
        get => _basalCalories;
        set => SetProperty(ref _basalCalories, value);
    }

    public decimal? BMI
    {
        get => _bmi;
        set => SetProperty(ref _bmi, value);
    }

    public string Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

    // Calculated properties
    public decimal BodyFatKg => BodyFatPercentage.HasValue ? (Weight * BodyFatPercentage.Value / 100) : 0;
    public decimal TotalBodyWaterKg => TotalBodyWaterPercentage.HasValue ? (Weight * TotalBodyWaterPercentage.Value / 100) : 0;
    public decimal MuscleKg => MusclePercentage.HasValue ? (Weight * MusclePercentage.Value / 100) : 0;

    public ICommand AddCommand { get; }
    public ICommand UpdateCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand RefreshCommand { get; }

    private async Task LoadObservationsAsync()
    {
        try
        {
            var observations = await _repository.GetByUserIdAsync(_userId);
            Observations.Clear();
            foreach (var obs in observations.OrderByDescending(o => o.ObservedAt))
            {
                Observations.Add(obs);
            }
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError($"Error loading observations: {ex.Message}");  // Changed
        }
    }

    private bool CanAdd()
    {
        return Weight > 0;
    }

    private async Task AddObservationAsync()
    {
        try
        {
            var observation = new WeightObservation
            {
                UserId = _userId,
                ObservedAt = ObservedDate.Add(ObservedTime),
                Weight = Weight,
                BodyFatPercentage = BodyFatPercentage,
                TotalBodyWaterPercentage = TotalBodyWaterPercentage,
                MusclePercentage = MusclePercentage,
                BoneWeightKg = BoneWeightKg,
                BasalCalories = BasalCalories,
                BMI = BMI,
                Notes = Notes
            };

            await _repository.AddAsync(observation);
            await LoadObservationsAsync();
            ClearForm();
            
            MessageBoxHelper.ShowSuccess("Observation added successfully!");  // Changed
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError($"Error adding observation: {ex.Message}");  // Changed
        }
    }

    private bool CanUpdate()
    {
        return SelectedObservation != null && Weight > 0;
    }

    private async Task UpdateObservationAsync()
    {
        if (SelectedObservation == null) return;

        try
        {
            SelectedObservation.ObservedAt = ObservedDate.Add(ObservedTime);
            SelectedObservation.Weight = Weight;
            SelectedObservation.BodyFatPercentage = BodyFatPercentage;
            SelectedObservation.TotalBodyWaterPercentage = TotalBodyWaterPercentage;
            SelectedObservation.MusclePercentage = MusclePercentage;
            SelectedObservation.BoneWeightKg = BoneWeightKg;
            SelectedObservation.BasalCalories = BasalCalories;
            SelectedObservation.BMI = BMI;
            SelectedObservation.Notes = Notes;

            await _repository.UpdateAsync(SelectedObservation);
            await LoadObservationsAsync();
            ClearForm();
            
            MessageBoxHelper.ShowSuccess("Observation updated successfully!");  // Changed
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError($"Error updating observation: {ex.Message}");  // Changed
        }
    }

    private bool CanDelete()
    {
        return SelectedObservation != null;
    }

    private async Task DeleteObservationAsync()
    {
        if (SelectedObservation == null) return;

        if (!MessageBoxHelper.ShowConfirm("Are you sure you want to delete this observation?", "Confirm Delete"))
            return;

        try
        {
            await _repository.DeleteAsync(SelectedObservation.ObservationId);
            await LoadObservationsAsync();
            ClearForm();
            
            MessageBoxHelper.ShowSuccess("Observation deleted successfully!");  // Changed
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError($"Error deleting observation: {ex.Message}");  // Changed
        }
    }

    private void ClearForm()
    {
        SelectedObservation = null;
        ObservedDate = DateTime.Today;
        ObservedTime = DateTime.Now.TimeOfDay;
        Weight = 0;
        BodyFatPercentage = null;
        TotalBodyWaterPercentage = null;
        MusclePercentage = null;
        BoneWeightKg = null;
        BasalCalories = null;
        BMI = null;
        Notes = string.Empty;
    }
}