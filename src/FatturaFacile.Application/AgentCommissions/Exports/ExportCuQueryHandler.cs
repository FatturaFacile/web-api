// <copyright file="ExportCuQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AgentCommissions.Common;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Exports;

/// <summary>
/// Handles <see cref="ExportCuQuery"/>.
/// </summary>
/// <param name="exports">The export service.</param>
public sealed class ExportCuQueryHandler(ComplianceExportService exports) : IRequestHandler<ExportCuQuery, AgentExportFile>
{
    /// <inheritdoc/>
    public Task<AgentExportFile> Handle(ExportCuQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AgentExportFile> HandleCoreAsync(ExportCuQuery query, CancellationToken cancellationToken)
    {
        var year = QueryText.WholeNumber(query.Year)!.Value;
        var content = await exports.CuAsync(year, ComplianceExportService.LocaleOf(query.Locale), cancellationToken).ConfigureAwait(false);
        return new AgentExportFile(content, AgentExportFile.CsvContentType, $"cu-agents-{year.ToString(CultureInfo.InvariantCulture)}.csv");
    }
}
