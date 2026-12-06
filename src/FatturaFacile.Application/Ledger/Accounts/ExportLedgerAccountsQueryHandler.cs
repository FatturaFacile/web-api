// <copyright file="ExportLedgerAccountsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Handles <see cref="ExportLedgerAccountsQuery"/> (Laravel "ExportChartOfAccountsHandler").
/// </summary>
/// <param name="accounts">The account repository.</param>
/// <param name="mappings">The mapping repository.</param>
/// <param name="presenter">The account presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class ExportLedgerAccountsQueryHandler(
    IRepository<LedgerAccount> accounts,
    IRepository<LedgerAccountMapping> mappings,
    LedgerAccountPresenter presenter,
    IDateTimeProvider clock,
    ITenantProvider tenants) : IRequestHandler<ExportLedgerAccountsQuery, LedgerExportFile>
{
    /// <summary>
    /// The media type of the CSV file.
    /// </summary>
    public const string CsvContentType = "text/csv; charset=UTF-8";

    /// <summary>
    /// The media type of the XML file.
    /// </summary>
    public const string XmlContentType = "application/xml; charset=UTF-8";

    /// <summary>
    /// The media type of the Excel file.
    /// </summary>
    public const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportLedgerAccountsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(ExportLedgerAccountsQuery request, CancellationToken cancellationToken)
    {
        var every = await accounts.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var byId = every.GroupBy(a => a.Id).ToDictionary(g => g.Key, g => g.First());
        var selected = every
            .Where(a => (string.IsNullOrEmpty(request.TemplateCode) || string.Equals(a.TemplateCode, request.TemplateCode, StringComparison.Ordinal))
                && (request.IsActive is not { } active || a.IsActive == active))
            .OrderBy(a => a.AccountCode, StringComparer.Ordinal)
            .ToList();
        var allMappings = await mappings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var ids = selected.Select(a => a.Id).ToHashSet();
        var exported = allMappings
            .Where(m => ids.Count == 0 || ids.Contains(m.SourceAccountId))
            .OrderBy(m => m.SourceStandard, StringComparer.Ordinal)
            .ThenBy(m => m.TargetAccountCode, StringComparer.Ordinal)
            .ToList();
        var codes = await presenter.CodesForAsync(selected, cancellationToken).ConfigureAwait(false);
        var data = new LedgerExportData(selected, exported, byId, allMappings, codes);

        var now = clock.UtcNow;
        var date = now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return request.Format?.Trim().ToLowerInvariant() switch
        {
            "csv" => new LedgerExportFile(LedgerAccountsExporter.ToCsv(data), CsvContentType, $"chart-of-accounts-{date}.csv"),
            "xml" => new LedgerExportFile(
                LedgerAccountsExporter.ToXml(data, tenants.TenantId, request.TemplateCode, new DateTimeOffset(DateTime.SpecifyKind(now, DateTimeKind.Utc))),
                XmlContentType,
                $"chart-of-accounts-{date}.xml"),
            _ => new LedgerExportFile(LedgerAccountsExporter.ToXlsx(data), XlsxContentType, $"chart-of-accounts-{date}.xlsx"),
        };
    }
}
