using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using WeightAndNutritionTracker.Core.Models;

namespace WeightAndNutritionTracker.Data.Services;

public class MacronutrientCsvImportService
{
    public async Task<List<MacronutrientData>> ImportFromCsvAsync(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"CSV file not found: {filePath}");
        }

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            MissingFieldFound = null,
            HeaderValidated = null
        };

        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, config);
        
        csv.Context.RegisterClassMap<MacronutrientCsvMap>();
        
        var records = new List<MacronutrientData>();
        await foreach (var record in csv.GetRecordsAsync<MacronutrientData>())
        {
            records.Add(record);
        }
        
        return records;
    }
}

public class MacronutrientCsvMap : ClassMap<MacronutrientData>
{
    public MacronutrientCsvMap()
    {
        Map(m => m.FoodName).Name("Food");
        Map(m => m.ServingSizeGrams).Name("Amount");
        Map(m => m.CaloriesPerServing).Name("Energy kcal");
        Map(m => m.FatPerServing).Name("Fat g");
        Map(m => m.SaturatedFatPerServing).Name("of which saturates g");
        Map(m => m.CarbsPerServing).Name("Carbohydrate g");
        Map(m => m.SugarPerServing).Name("of which sugars g");
        Map(m => m.FibrePerServing).Name("Fibre g");
        Map(m => m.ProteinPerServing).Name("Protein g");
        Map(m => m.SaltPerServing).Name("Salt g");
        Map(m => m.FruitVegPerServing).Name("5 a day");
        // Ignore the "5 a day" column for now - we could add this to the model later if needed
    }
}