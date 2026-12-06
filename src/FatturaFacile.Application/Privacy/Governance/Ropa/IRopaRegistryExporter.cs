// <copyright file="IRopaRegistryExporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// Renders the processing activity register as a PDF or an Excel workbook.
/// </summary>
public interface IRopaRegistryExporter
{
    /// <summary>
    /// Renders the register.
    /// </summary>
    /// <param name="format">The format, "pdf" or "xlsx".</param>
    /// <param name="records">The activities, by code.</param>
    /// <param name="companyName">The legal name of the data controller.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public Task<RopaExportFile> ExportAsync(string format, IReadOnlyList<RopaRecordDto> records, string companyName, CancellationToken cancellationToken);
}
