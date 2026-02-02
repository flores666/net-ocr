using System.Globalization;
using System.Text.Json;
using NetOcr.Data;
using NetOcr.Models;
using NPOI.SS.UserModel;

namespace NetOcr.Services.Imports;

public interface IExcelImportService
{
    Task<ImportJob> ImportAsync(IFormFile file, CancellationToken cancellationToken);
}

public class ExcelImportService : IExcelImportService
{
    private readonly AppDbContext _dbContext;
    private readonly IFunctionAggregationCache _cache;

    public ExcelImportService(AppDbContext dbContext, IFunctionAggregationCache cache)
    {
        _dbContext = dbContext;
        _cache = cache;
    }

    public async Task<ImportJob> ImportAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var job = new ImportJob
        {
            Id = Guid.NewGuid(),
            FileName = file.FileName,
            Status = ImportStatus.Processing,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _dbContext.ImportJobs.Add(job);
        await _dbContext.SaveChangesAsync(cancellationToken);

        try
        {
            var rows = await ParseExcelAsync(file, job.Id, cancellationToken);
            await _dbContext.FunctionRows.AddRangeAsync(rows, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            await _cache.CacheAsync(rows
                .Select(row => new FunctionAggregationItem(
                    row.OrganizationCode ?? string.Empty,
                    row.StructuralUnitCode ?? string.Empty,
                    row.FunctionDescription ?? string.Empty)),
                cancellationToken);

            job.Status = ImportStatus.Completed;
            job.CompletedAt = DateTimeOffset.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            job.Status = ImportStatus.Failed;
            job.ErrorMessage = ex.Message;
            job.CompletedAt = DateTimeOffset.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
            throw;
        }

        return job;
    }

    private static async Task<List<FunctionRow>> ParseExcelAsync(IFormFile file, Guid importJobId, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        var workbook = WorkbookFactory.Create(stream);
        var sheet = workbook.GetSheetAt(0);
        var headerRowIndex = sheet.FirstRowNum;
        var headerRow = sheet.GetRow(headerRowIndex);
        if (headerRow is null)
        {
            return new List<FunctionRow>();
        }

        var formatter = new DataFormatter(CultureInfo.InvariantCulture);
        var evaluator = workbook.GetCreationHelper().CreateFormulaEvaluator();
        var headers = new List<string>();
        var maxColumn = headerRow.LastCellNum;
        for (var i = 0; i < maxColumn; i++)
        {
            var cell = headerRow.GetCell(i);
            var header = GetCellValue(cell, formatter, evaluator);
            if (string.IsNullOrWhiteSpace(header))
            {
                header = $"Column{i + 1}";
            }

            headers.Add(header);
        }

        var rows = new List<FunctionRow>();
        for (var rowIndex = headerRowIndex + 1; rowIndex <= sheet.LastRowNum; rowIndex++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var row = sheet.GetRow(rowIndex);
            if (row is null)
            {
                continue;
            }

            var data = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            var hasValue = false;
            for (var colIndex = 0; colIndex < headers.Count; colIndex++)
            {
                var cell = row.GetCell(colIndex, MissingCellPolicy.RETURN_BLANK_AS_NULL);
                var value = GetCellValue(cell, formatter, evaluator);
                if (!string.IsNullOrWhiteSpace(value))
                {
                    hasValue = true;
                }

                data[headers[colIndex]] = value;
            }

            if (!hasValue)
            {
                continue;
            }

            data.TryGetValue("organization_code", out var organizationCode);
            data.TryGetValue("code_structural_unit", out var structuralUnitCode);
            data.TryGetValue("function_description", out var functionDescription);

            rows.Add(new FunctionRow
            {
                Id = Guid.NewGuid(),
                ImportJobId = importJobId,
                OrganizationCode = NormalizeValue(organizationCode),
                StructuralUnitCode = NormalizeValue(structuralUnitCode),
                FunctionDescription = NormalizeValue(functionDescription),
                DataJson = JsonSerializer.Serialize(data),
                CreatedAt = DateTimeOffset.UtcNow
            });
        }

        return rows;
    }

    private static string? GetCellValue(ICell? cell, DataFormatter formatter, IFormulaEvaluator evaluator)
    {
        if (cell is null)
        {
            return null;
        }

        var value = formatter.FormatCellValue(cell, evaluator);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static string? NormalizeValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
