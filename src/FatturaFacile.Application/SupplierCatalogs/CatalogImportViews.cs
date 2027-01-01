// <copyright file="CatalogImportViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.SupplierCatalogs;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Maps import runs to their view.</summary>
public static class CatalogImportViews
{
    /// <summary>Runs the map operation.</summary>
    /// <param name="row">The row.</param>
    /// <param name="supplierName">The supplier name.</param>
    /// <returns>The result of the map operation.</returns>
    public static CatalogImportDto Map(ExternalCatalogImport row, string? supplierName)
    {
        ArgumentNullException.ThrowIfNull(row);
        var percent = row.TotalRows > 0 ? (int)Math.Min(100L, 100L * row.ProcessedRows / row.TotalRows) : Fallback(row.Status);
        IReadOnlyList<CatalogRowError> errors = row.ErrorLog is null ? [] : JsonSerializer.Deserialize<List<CatalogRowError>>(row.ErrorLog) ?? [];
        return new CatalogImportDto(
            row.Id,
            row.SupplierId,
            supplierName,
            row.Format,
            row.DetectedFormat,
            row.Status,
            row.FileName,
            row.FileSize,
            row.Charset,
            row.Currency,
            row.DiffThreshold,
            row.TotalRows,
            row.ProcessedRows,
            percent,
            row.InsertedRows,
            row.UpdatedRows,
            row.SkippedRows,
            row.ErrorRows,
            errors,
            row.ErrorSummary,
            row.DiffReportId,
            row.StartedAt,
            row.FinishedAt,
            row.CreatedAt);
    }

    private static int Fallback(string status) => string.Equals(status, CatalogVocabulary.ImportCompleted, StringComparison.Ordinal) ? 100 : 0;
}
