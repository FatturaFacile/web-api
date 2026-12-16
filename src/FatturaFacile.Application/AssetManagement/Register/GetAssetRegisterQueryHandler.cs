// <copyright file="GetAssetRegisterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Register;

/// <summary>Handles <see cref="GetAssetRegisterQuery"/>.</summary>
/// <param name="builder">The row builder.</param>
/// <param name="pdf">The PDF writer.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenant">The company of the request.</param>
/// <param name="clock">The clock.</param>
public sealed class GetAssetRegisterQueryHandler(
    AssetRegisterBuilder builder,
    AssetRegisterPdfWriter pdf,
    IRepository<Tenant> tenants,
    ITenantProvider tenant,
    IDateTimeProvider clock) : IRequestHandler<GetAssetRegisterQuery, AssetRegisterReport>
{
    private const int DefaultPerPage = 50;

    /// <inheritdoc/>
    public Task<AssetRegisterReport> Handle(GetAssetRegisterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static int Number(string? value, int fallback) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) && number > 0 ? number : fallback;

    private static AssetRegisterTotalsDto Totals(AssetRegisterAmounts sum) => new()
    {
        CostStart = AssetFormat.Money(sum.CostStart),
        Additions = AssetFormat.Money(sum.Additions),
        ImprovementsYear = AssetFormat.Money(sum.Improvements),
        DisposalsCost = AssetFormat.Money(sum.DisposalsCost),
        CostEnd = AssetFormat.Money(sum.CostEnd),
        AccumulatedStart = AssetFormat.Money(sum.AccumulatedStart),
        DepreciationYear = AssetFormat.Money(sum.Depreciation),
        DisposalsAccumulated = AssetFormat.Money(sum.DisposalsAccumulated),
        AccumulatedEnd = AssetFormat.Money(sum.AccumulatedEnd),
        ValueAdjustments = AssetFormat.Money(sum.ValueAdjustments),
        NetBookValueEnd = AssetFormat.Money(sum.NetBookValue),
    };

    private static AssetRegisterSubtotalDto Subtotal(string code, string name, int count, AssetRegisterTotalsDto totals) => new()
    {
        CategoryCode = code,
        CategoryName = name,
        AssetsCount = count,
        CostStart = totals.CostStart,
        Additions = totals.Additions,
        ImprovementsYear = totals.ImprovementsYear,
        DisposalsCost = totals.DisposalsCost,
        CostEnd = totals.CostEnd,
        AccumulatedStart = totals.AccumulatedStart,
        DepreciationYear = totals.DepreciationYear,
        DisposalsAccumulated = totals.DisposalsAccumulated,
        AccumulatedEnd = totals.AccumulatedEnd,
        ValueAdjustments = totals.ValueAdjustments,
        NetBookValueEnd = totals.NetBookValueEnd,
    };

    private static string DefaultCurrency(bool swiss) => swiss ? "CHF" : "EUR";

    private static List<AssetRegisterSubtotalDto> Subtotals(IReadOnlyList<(AssetRegisterRowDto Row, AssetRegisterAmounts Amounts)> built)
    {
        List<AssetRegisterSubtotalDto> subtotals = [];
        var groups = built.GroupBy(b => b.Row.CategoryCode.Length == 0 ? "UNCATEGORIZED" : b.Row.CategoryCode, StringComparer.Ordinal);
        foreach (var group in groups.OrderBy(g => g.Key, StringComparer.Ordinal))
        {
            var name = group.First().Row.CategoryName;
            var sum = group.Aggregate(AssetRegisterAmounts.Zero, (total, b) => total.Plus(b.Amounts));
            subtotals.Add(Subtotal(group.Key, name.Length == 0 ? group.Key : name, group.Count(), Totals(sum)));
        }

        return subtotals;
    }

    private async Task<AssetRegisterReport> HandleCoreAsync(GetAssetRegisterQuery request, CancellationToken cancellationToken)
    {
        var year = Number(request.Year, clock.UtcNow.Year);
        var ledger = AssetLedgers.Normalize(request.LedgerType);
        var built = await builder.BuildAsync(year, ledger, cancellationToken).ConfigureAwait(false);
        var rows = built.Select(b => b.Row).ToList();
        if (string.Equals(request.Format, "csv", StringComparison.Ordinal))
        {
            return new AssetRegisterReport { File = AssetRegisterCsvWriter.Write(rows, year, ledger) };
        }

        var header = await HeaderAsync(request.Jurisdiction, year, ledger, cancellationToken).ConfigureAwait(false);
        var totals = Totals(built.Aggregate(AssetRegisterAmounts.Zero, (sum, b) => sum.Plus(b.Amounts)));
        if (string.Equals(request.Format, "pdf", StringComparison.Ordinal))
        {
            return new AssetRegisterReport { File = await pdf.WriteAsync(header, rows, totals, request.Locale, cancellationToken).ConfigureAwait(false) };
        }

        var perPage = Number(request.PerPage, DefaultPerPage);
        var page = Number(request.Page, 1);
        var subtotals = Subtotals(built);
        return new AssetRegisterReport
        {
            Rows = [.. rows.Skip((int)Math.Min((long)(page - 1) * perPage, rows.Count)).Take(perPage)],
            CurrentPage = page,
            LastPage = Math.Max(1, (rows.Count + perPage - 1) / perPage),
            Total = rows.Count,
            Header = header,
            Totals = totals,
            CategorySubtotals = subtotals,
        };
    }

    private async Task<AssetRegisterHeaderDto> HeaderAsync(string? jurisdiction, int year, string ledger, CancellationToken cancellationToken)
    {
        var company = tenant.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var currency = company?.DefaultCurrency;
        var swiss = string.Equals(string.IsNullOrEmpty(jurisdiction) ? company?.Country : jurisdiction, "CH", StringComparison.OrdinalIgnoreCase);
        var taxId = swiss ? company?.UidNumber ?? company?.VatNumber : company?.VatNumber;
        return new AssetRegisterHeaderDto
        {
            CompanyName = company?.Name ?? string.Empty,
            LegalName = string.IsNullOrWhiteSpace(company?.LegalName) ? company?.Name ?? string.Empty : company.LegalName,
            TaxId = taxId ?? string.Empty,
            FiscalCode = company?.FiscalCode ?? string.Empty,
            Jurisdiction = swiss ? "CH" : "IT",
            LegalReference = swiss ? "Art. 958c / Art. 960a CO (OR) - Anlagebuchhaltung" : "Art. 16 D.P.R. 600/1973 - Registro dei Beni Ammortizzabili",
            Currency = string.IsNullOrWhiteSpace(currency) ? DefaultCurrency(swiss) : currency,
            Year = year,
            LedgerType = ledger,
            GeneratedAt = clock.UtcNow,
        };
    }
}
