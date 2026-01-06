namespace WeightAndNutritionTracker.Core.Interfaces;

public interface IDataExportService
{
    Task ExportAllToCsvAsync(string exportDirectory);
    Task ImportAllFromCsvAsync(string importDirectory);
}