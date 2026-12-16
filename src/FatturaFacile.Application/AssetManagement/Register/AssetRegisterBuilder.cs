// <copyright file="AssetRegisterBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.AssetManagement.Depreciation;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AssetManagement.Register;

/// <summary>
/// Computes every row of the register of a year and ledger (Laravel "AssetRegisterReportService"). Unlike the legacy service the
/// capitalized maintenance work orders count as improvements of their year, not as opening cost.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="books">The asset books.</param>
/// <param name="categories">The categories.</param>
/// <param name="history">The charges, disposals and improvements.</param>
/// <param name="contacts">The suppliers.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class AssetRegisterBuilder(
    IRepository<ManagedAsset> assets,
    IRepository<AssetBook> books,
    IRepository<AssetCategory> categories,
    AssetRegisterHistoryReader history,
    IRepository<Contact> contacts,
    IQueryExecutor executor,
    IDateTimeProvider clock)
{
    /// <summary>Builds the rows by asset number.</summary>
    /// <param name="year">The year.</param>
    /// <param name="ledgerType">The normalized ledger.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows with their raw amounts.</returns>
    public async Task<IReadOnlyList<(AssetRegisterRowDto Row, AssetRegisterAmounts Amounts)>> BuildAsync(int year, string ledgerType, CancellationToken cancellationToken)
    {
        var yearStart = new DateOnly(year, 1, 1);
        var yearEnd = new DateOnly(year, 12, 31);
        var query =
            from book in books.Query()
            join asset in assets.Query() on book.AssetId equals asset.Id
            where book.LedgerType == ledgerType
            where asset.CapitalizationDate != null && asset.CapitalizationDate <= yearEnd
            where asset.DisposalDate == null || asset.DisposalDate >= yearStart
            orderby asset.AssetNumber
            select new { Book = book, Asset = asset };
        var found = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            return [];
        }

        var ids = found.Select(f => f.Asset.Id).ToList();
        var categoryIds = found.Select(f => f.Asset.CategoryId).Distinct().ToList();
        var supplierIds = found.Select(f => f.Asset.SupplierId).OfType<Guid>().Distinct().ToList();
        var names = (await categories.ListAsync(c => categoryIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var suppliers = supplierIds.Count == 0
            ? []
            : (await contacts.ListAsync(c => supplierIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.CompanyName ?? string.Empty);
        var charges = await history.ChargesAsync(ids, ledgerType, cancellationToken).ConfigureAwait(false);
        var released = await history.DisposalsAsync(ids, cancellationToken).ConfigureAwait(false);
        var added = await history.ImprovementsAsync(ids, ledgerType, cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(clock.UtcNow);

        List<(AssetRegisterRowDto Row, AssetRegisterAmounts Amounts)> rows = [with(found.Count)];
        foreach (var f in found)
        {
            var disposed = Disposals.Of(released[f.Asset.Id], ledgerType, year);
            var amounts = Amounts(f.Asset, f.Book, ledgerType, year, disposed, charges[f.Asset.Id], added[f.Asset.Id]);
            var category = names.GetValueOrDefault(f.Asset.CategoryId);
            var incentive = FiscalIncentiveCalculator.Summarize(f.Asset, today);
            var row = Row(f.Asset, f.Book, ledgerType, year, amounts) with
            {
                CategoryCode = category?.Code ?? string.Empty,
                CategoryName = category?.Name ?? string.Empty,
                SupplierName = f.Asset.SupplierId is { } supplier ? suppliers.GetValueOrDefault(supplier, string.Empty) : string.Empty,
                IncentiveRegime = incentive.Regime,
                IncentiveTaxCreditYear = incentive.AnnualInstallments.GetValueOrDefault(year.ToString(System.Globalization.CultureInfo.InvariantCulture), "0.00"),
            };
            rows.Add((row, amounts));
        }

        return rows;
    }

    private static AssetRegisterRowDto Row(ManagedAsset asset, AssetBook book, string ledgerType, int year, AssetRegisterAmounts amounts)
    {
        var statutory = string.Equals(ledgerType, AssetLedgers.Statutory, StringComparison.Ordinal);
        return new AssetRegisterRowDto
        {
            AssetId = asset.Id,
            AssetNumber = asset.AssetNumber,
            Name = asset.Name,
            AcquisitionDate = asset.AcquisitionDate,
            CapitalizationDate = asset.CapitalizationDate,
            InServiceDate = asset.InServiceDate,
            DisposalDate = asset.DisposalDate,
            PurchaseInvoiceNumber = asset.PurchaseInvoiceNumber ?? string.Empty,
            DepreciationMethod = book.DepreciationMethod,
            FiscalRegime = book.FiscalRegime ?? (statutory ? "civil_linear" : string.Empty),
            FirstYearHalfApplied = book.FirstYearHalfRate && asset.CapitalizationDate?.Year == year,
            RatePercent = AssetFormat.Rate(BookDepreciationCalculator.AnnualRatePercent(book), 4),
            OpeningNetBookValue = AssetFormat.Money(Math.Max(0m, amounts.CostStart - amounts.AccumulatedStart)),
            CostStart = AssetFormat.Money(amounts.CostStart),
            Additions = AssetFormat.Money(amounts.Additions),
            ImprovementsYear = AssetFormat.Money(amounts.Improvements),
            DisposalsCost = AssetFormat.Money(amounts.DisposalsCost),
            CostEnd = AssetFormat.Money(amounts.CostEnd),
            AccumulatedStart = AssetFormat.Money(amounts.AccumulatedStart),
            DepreciationYear = AssetFormat.Money(amounts.Depreciation),
            DisposalsAccumulated = AssetFormat.Money(amounts.DisposalsAccumulated),
            AccumulatedEnd = AssetFormat.Money(amounts.AccumulatedEnd),
            ValueAdjustments = AssetFormat.Money(amounts.ValueAdjustments),
            NetBookValueEnd = AssetFormat.Money(amounts.NetBookValue),
        };
    }

    private static AssetRegisterAmounts Amounts(
        ManagedAsset asset,
        AssetBook book,
        string ledgerType,
        int year,
        Disposals disposed,
        IEnumerable<DepreciationSchedule> charges,
        IEnumerable<(int Year, decimal Amount)> added)
    {
        var yearly = charges.Select(s => (Year: PeriodYear(s.PeriodCode), s.DepreciationAmount)).ToList();
        var depreciation = AssetFormat.Round2(yearly.Where(c => c.Year == year).Sum(c => c.DepreciationAmount));
        var accumulatedEnd = AssetFormat.Round2(yearly.Where(c => c.Year <= year).Sum(c => c.DepreciationAmount) - disposed.AccumulatedUpToYear);
        var accumulatedStart = AssetFormat.Round2(accumulatedEnd - depreciation + disposed.AccumulatedInYear);
        var improvements = added.ToList();
        var inYear = AssetFormat.Round2(improvements.Where(i => i.Year == year).Sum(i => i.Amount));
        var afterYear = improvements.Where(i => i.Year > year).Sum(i => i.Amount);
        var costEnd = AssetFormat.Round2(Math.Max(0m, book.Cost + disposed.CostAfterYear - afterYear));
        var additions = asset.CapitalizationDate?.Year == year ? AssetFormat.Round2(Math.Max(0m, costEnd + disposed.CostInYear - inYear)) : 0m;
        var costStart = AssetFormat.Round2(Math.Max(0m, costEnd + disposed.CostInYear - additions - inYear));
        var adjustments = string.Equals(ledgerType, AssetLedgers.Statutory, StringComparison.Ordinal)
            ? AssetFormat.Round2(asset.ImpairmentLossTotal - asset.RevaluationSurplusTotal)
            : AssetFormat.Round2(book.ImpairmentLossTotal);
        return new AssetRegisterAmounts(
            costStart,
            additions,
            inYear,
            AssetFormat.Round2(disposed.CostInYear),
            costEnd,
            accumulatedStart,
            depreciation,
            AssetFormat.Round2(disposed.AccumulatedInYear),
            accumulatedEnd,
            adjustments,
            AssetFormat.Round2(Math.Max(0m, costEnd - accumulatedEnd - adjustments)));
    }

    private static int PeriodYear(string periodCode) =>
        periodCode.Length >= 4 && int.TryParse(periodCode.AsSpan(0, 4), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var year)
            ? year
            : int.MaxValue;
}
