// <copyright file="CatalogImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>An import run.</summary>
/// <param name="Id">The id.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="Format">The format.</param>
/// <param name="DetectedFormat">The detected format.</param>
/// <param name="Status">The status.</param>
/// <param name="FileName">The file name.</param>
/// <param name="FileSize">The file size.</param>
/// <param name="Charset">The charset.</param>
/// <param name="Currency">The currency.</param>
/// <param name="DiffThreshold">The diff threshold.</param>
/// <param name="TotalRows">The total rows.</param>
/// <param name="ProcessedRows">The processed rows.</param>
/// <param name="ProgressPercent">The progress percent.</param>
/// <param name="InsertedRows">The inserted rows.</param>
/// <param name="UpdatedRows">The updated rows.</param>
/// <param name="SkippedRows">The skipped rows.</param>
/// <param name="ErrorRows">The error rows.</param>
/// <param name="ErrorLog">The error log.</param>
/// <param name="ErrorSummary">The error summary.</param>
/// <param name="DiffReportId">The diff report id.</param>
/// <param name="StartedAt">The started at.</param>
/// <param name="FinishedAt">The finished at.</param>
/// <param name="CreatedAt">The created at.</param>
public sealed record CatalogImportDto(
    Guid Id,
    Guid SupplierId,
    string? SupplierName,
    string Format,
    string? DetectedFormat,
    string Status,
    string FileName,
    long FileSize,
    string? Charset,
    string Currency,
    decimal DiffThreshold,
    int TotalRows,
    int ProcessedRows,
    int ProgressPercent,
    int InsertedRows,
    int UpdatedRows,
    int SkippedRows,
    int ErrorRows,
    IReadOnlyList<CatalogRowError> ErrorLog,
    string? ErrorSummary,
    Guid? DiffReportId,
    DateTime? StartedAt,
    DateTime? FinishedAt,
    DateTime? CreatedAt);
