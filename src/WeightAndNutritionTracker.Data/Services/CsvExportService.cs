using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using WeightAndNutritionTracker.Core.Interfaces;
using WeightAndNutritionTracker.Core.Models;
using WeightAndNutritionTracker.Data.Context;

namespace WeightAndNutritionTracker.Data.Services;

public class CsvExportService : IDataExportService
{
    private readonly AppDbContext _context;

    public CsvExportService(AppDbContext context)
    {
        _context = context;
    }

    public async Task ExportAllToCsvAsync(string exportDirectory)
    {
        if (!Directory.Exists(exportDirectory))
        {
            Directory.CreateDirectory(exportDirectory);
        }

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
        };

        // Export Users
        await ExportToCsvAsync(
            await _context.Users.ToListAsync(),
            Path.Combine(exportDirectory, "Users.csv"),
            config
        );

        // Export WeightObservations
        await ExportToCsvAsync(
            await _context.WeightObservations.ToListAsync(),
            Path.Combine(exportDirectory, "WeightObservations.csv"),
            config
        );

        // Export MacronutrientData
        await ExportToCsvAsync(
            await _context.MacronutrientData.ToListAsync(),
            Path.Combine(exportDirectory, "MacronutrientData.csv"),
            config
        );

        // Export BlotterEntries
        var blotterEntries = await _context.BlotterEntries
            .Select(b => new
            {
                b.EntryId,
                b.UserId,
                b.Date,
                b.FoodItemId,
                b.AmountGrams,
                b.SortOrder,
                b.ShowDividerAfter
            })
            .ToListAsync();

        await ExportToCsvAsync(
            blotterEntries,
            Path.Combine(exportDirectory, "BlotterEntries.csv"),
            config
        );
    }

    public async Task ImportAllFromCsvAsync(string importDirectory)
    {
        if (!Directory.Exists(importDirectory))
        {
            throw new DirectoryNotFoundException($"Import directory not found: {importDirectory}");
        }

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
        };

        // Clear existing data (be careful with this in production!)
        _context.BlotterEntries.RemoveRange(_context.BlotterEntries);
        _context.WeightObservations.RemoveRange(_context.WeightObservations);
        _context.MacronutrientData.RemoveRange(_context.MacronutrientData);
        _context.Users.RemoveRange(_context.Users);
        await _context.SaveChangesAsync();

        // Import Users
        var users = await ImportFromCsvAsync<User>(
            Path.Combine(importDirectory, "Users.csv"),
            config
        );
        await _context.Users.AddRangeAsync(users);
        await _context.SaveChangesAsync();

        // Import MacronutrientData
        var macronutrients = await ImportFromCsvAsync<MacronutrientData>(
            Path.Combine(importDirectory, "MacronutrientData.csv"),
            config
        );
        await _context.MacronutrientData.AddRangeAsync(macronutrients);
        await _context.SaveChangesAsync();

        // Import WeightObservations
        var weightObservations = await ImportFromCsvAsync<WeightObservation>(
            Path.Combine(importDirectory, "WeightObservations.csv"),
            config
        );
        await _context.WeightObservations.AddRangeAsync(weightObservations);
        await _context.SaveChangesAsync();

        // Import BlotterEntries
        var blotterEntries = await ImportFromCsvAsync<BlotterEntry>(
            Path.Combine(importDirectory, "BlotterEntries.csv"),
            config
        );
        await _context.BlotterEntries.AddRangeAsync(blotterEntries);
        await _context.SaveChangesAsync();
    }

    private async Task ExportToCsvAsync<T>(IEnumerable<T> records, string filePath, CsvConfiguration config)
    {
        await using var writer = new StreamWriter(filePath);
        await using var csv = new CsvWriter(writer, config);
        await csv.WriteRecordsAsync(records);
    }

    private async Task<List<T>> ImportFromCsvAsync<T>(string filePath, CsvConfiguration config)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"CSV file not found: {filePath}");
        }

        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, config);
        var records = csv.GetRecordsAsync<T>();
        var result = new List<T>();
        
        await foreach (var record in records)
        {
            result.Add(record);
        }
        
        return result;
    }
}