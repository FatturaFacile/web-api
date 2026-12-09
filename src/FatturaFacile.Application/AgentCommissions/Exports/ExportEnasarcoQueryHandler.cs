// <copyright file="ExportEnasarcoQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AgentCommissions.Common;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Exports;

/// <summary>
/// Handles <see cref="ExportEnasarcoQuery"/>.
/// </summary>
/// <param name="exports">The export service.</param>
public sealed class ExportEnasarcoQueryHandler(ComplianceExportService exports) : IRequestHandler<ExportEnasarcoQuery, AgentExportFile>
{
    /// <inheritdoc/>
    public Task<AgentExportFile> Handle(ExportEnasarcoQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AgentExportFile> HandleCoreAsync(ExportEnasarcoQuery query, CancellationToken cancellationToken)
    {
        var year = QueryText.WholeNumber(query.Year)!.Value;
        var quarter = QueryText.WholeNumber(query.Quarter);
        var content = await exports.EnasarcoAsync(year, quarter, ComplianceExportService.LocaleOf(query.Locale), cancellationToken).ConfigureAwait(false);
        var suffix = quarter is { } value ? "-q" + value.ToString(CultureInfo.InvariantCulture) : string.Empty;
        return new AgentExportFile(content, AgentExportFile.CsvContentType, $"enasarco-{year.ToString(CultureInfo.InvariantCulture)}{suffix}.csv");
    }
}
