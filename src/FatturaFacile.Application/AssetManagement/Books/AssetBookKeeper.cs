// <copyright file="AssetBookKeeper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AssetManagement.Books;

/// <summary>
/// Keeps the parallel books of an asset (Laravel "AssetBookService"). The statutory (civil) book mirrors the asset master record and posts
/// to the general ledger; the tax (fiscal) book takes the fiscal parameters of the category and falls back to the civil ones where the
/// category leaves them empty; the IFRS and management books start from the civil parameters. The keeper remembers the books it created
/// until the request ends, so a book is never created twice before the changes are saved.
/// </summary>
/// <param name="books">The books.</param>
/// <param name="categories">The categories.</param>
/// <param name="rates">The fiscal depreciation rates.</param>
public sealed class AssetBookKeeper(IRepository<AssetBook> books, IRepository<AssetCategory> categories, IRepository<FiscalDepreciationRate> rates)
{
    private const decimal MemoriaValue = 1m;

    private readonly Dictionary<(Guid AssetId, string Ledger), AssetBook> _known = [];
    private readonly HashSet<Guid> _created = [];
    private readonly Dictionary<Guid, AssetCategory?> _categories = [];

    /// <summary>
    /// After a revaluation, impairment, reversal or improvement the new carrying amount is depreciated prospectively over the remaining
    /// useful life: the depreciable base is the carrying amount less the salvage value and the life is what is left at the date.
    /// </summary>
    /// <param name="asset">The asset; its depreciable base, useful life and metadata are changed (not saved).</param>
    /// <param name="carryingAfter">The new carrying amount.</param>
    /// <param name="date">The date of the valuation, improvement or reversal.</param>
    public static void RebaseOnRemainingLife(ManagedAsset asset, decimal carryingAfter, DateOnly date)
    {
        ArgumentNullException.ThrowIfNull(asset);
        var start = asset.DepreciationStartDate ?? asset.InServiceDate;
        var elapsedMonths = start is { } from ? Math.Max(0, ((date.Year - from.Year) * 12) + date.Month - from.Month + 1) : 0;
        var elapsedBeforeLastReset = AssetMetadata.ReadInt(asset.MetadataJson, "life_months_elapsed");
        asset.DepreciableBase = AssetFormat.Round2(Math.Max(0m, carryingAfter - asset.SalvageValue));
        asset.UsefulLifeMonths = Math.Max(1, asset.UsefulLifeMonths - Math.Max(0, elapsedMonths - elapsedBeforeLastReset));
        asset.MetadataJson = AssetMetadata.Set(asset.MetadataJson, "life_months_elapsed", elapsedMonths);
    }

    /// <summary>Sets the parameters of a book from a fiscal rate.</summary>
    /// <param name="book">The book.</param>
    /// <param name="rate">The fiscal rate.</param>
    /// <param name="immediateExpensing">Whether the whole cost is expensed at once.</param>
    /// <param name="preferredRegime">The regime asked for, if any.</param>
    public static void ApplyFiscalRate(AssetBook book, FiscalDepreciationRate rate, bool immediateExpensing, string? preferredRegime)
    {
        ArgumentNullException.ThrowIfNull(book);
        ArgumentNullException.ThrowIfNull(rate);
        book.FiscalRateId = rate.Id;
        var isSwiss = string.Equals(rate.Jurisdiction, "CH", StringComparison.Ordinal);
        if (immediateExpensing)
        {
            book.FiscalRegime = "ch_afc_immediate";
            book.DepreciationMethod = "immediate_expensing";
            book.ImmediateExpensing = true;
            book.SwitchToStraightLine = false;
            book.FirstYearHalfRate = false;
            book.ProMemoriaValue = isSwiss && book.SalvageValue == 0m ? MemoriaValue : null;
            return;
        }

        if (isSwiss)
        {
            var useLinear = string.Equals(preferredRegime, "ch_afc_linear", StringComparison.Ordinal) || rate.DecliningRatePercent is not > 0m;
            if (useLinear && rate.LinearRatePercent is > 0m)
            {
                book.FiscalRegime = "ch_afc_linear";
                book.DepreciationMethod = "straight_line";
                book.RatePercent = rate.LinearRatePercent;
                book.SwitchToStraightLine = true;
                book.FirstYearHalfRate = false;
                book.ImmediateExpensing = false;
            }
            else if (rate.DecliningRatePercent is > 0m)
            {
                book.FiscalRegime = "ch_afc_degressive";
                book.DepreciationMethod = "declining_balance";
                book.RatePercent = rate.DecliningRatePercent;
                book.SwitchToStraightLine = false;
                book.FirstYearHalfRate = false;
                book.ImmediateExpensing = false;
                book.ProRataConvention = "full";
                book.ProMemoriaValue = book.SalvageValue == 0m ? MemoriaValue : null;
            }

            return;
        }

        book.FiscalRegime = "it_dm_1988";
        book.DepreciationMethod = "straight_line";
        book.RatePercent = rate.LinearRatePercent;
        book.FirstYearHalfRate = rate.FirstYearHalfRate;
        book.ProRataConvention = rate.FirstYearHalfRate ? "half_year" : "full";
        book.SwitchToStraightLine = true;
        book.ImmediateExpensing = false;
    }

    /// <summary>
    /// The book of the asset for a ledger, created from the asset and its category when missing. Callers that change values must keep the
    /// asset unchanged by others until they save.
    /// </summary>
    /// <param name="asset">The asset.</param>
    /// <param name="ledgerType">The ledger type or one of its aliases.</param>
    /// <param name="persist">Whether a new book is stored and the statutory book is brought in line with the asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The book.</returns>
    public Task<AssetBook> BookForAsync(ManagedAsset asset, string ledgerType, bool persist, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asset);
        return BookForCoreAsync(asset, AssetLedgers.Normalize(ledgerType), persist, cancellationToken);
    }

    /// <summary>Creates the statutory and tax books of a capitalized asset.</summary>
    /// <param name="asset">The asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when both books exist.</returns>
    public async Task OpenBooksAsync(ManagedAsset asset, CancellationToken cancellationToken)
    {
        _ = await BookForAsync(asset, AssetLedgers.Statutory, persist: true, cancellationToken).ConfigureAwait(false);
        _ = await BookForAsync(asset, AssetLedgers.Tax, persist: true, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The fiscal rate with an identifier, if it exists.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate, or <see langword="null"/>.</returns>
    public Task<FiscalDepreciationRate?> RateAsync(Guid id, CancellationToken cancellationToken) => rates.GetByIdAsync(id, cancellationToken);

    /// <summary>Stores the changes of a book the keeper handed out.</summary>
    /// <param name="book">The book.</param>
    public void Save(AssetBook book)
    {
        ArgumentNullException.ThrowIfNull(book);
        if (!_created.Contains(book.Id))
        {
            books.Update(book);
        }
    }

    /// <summary>The books of an asset, ordered by ledger type.</summary>
    /// <param name="asset">The asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The books.</returns>
    public Task<IReadOnlyList<AssetBook>> AllBooksAsync(ManagedAsset asset, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asset);
        return AllBooksCoreAsync(asset, cancellationToken);
    }

    /// <summary>
    /// Scales every book of the asset by a remaining fraction (a partial disposal), or closes them all when nothing remains.
    /// </summary>
    /// <param name="asset">The asset.</param>
    /// <param name="disposedFraction">The disposed share, 0 to 1.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The disposed share of each book, keyed by ledger type.</returns>
    public Task<IReadOnlyDictionary<string, BookShare>> DisposeShareAsync(ManagedAsset asset, decimal disposedFraction, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asset);
        return DisposeShareCoreAsync(asset, disposedFraction, cancellationToken);
    }

    /// <summary>
    /// Adds a capitalized improvement to every book of the asset (the tax book only when asked): cost, depreciable base, net book value and
    /// the useful life grow prospectively.
    /// </summary>
    /// <param name="asset">The asset, already changed by the improvement.</param>
    /// <param name="amount">The improvement.</param>
    /// <param name="affectsTaxBook">Whether the tax book takes it too.</param>
    /// <param name="extendsUsefulLifeMonths">The months added to the useful life.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the books are changed.</returns>
    public Task AddCostAsync(ManagedAsset asset, decimal amount, bool affectsTaxBook, int extendsUsefulLifeMonths, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asset);
        return AddCostCoreAsync(asset, amount, affectsTaxBook, extendsUsefulLifeMonths, cancellationToken);
    }

    /// <summary>Writes a permanent impairment down to the tax book when the fiscal rules recognise it (Swiss CO art. 960a).</summary>
    /// <param name="asset">The asset.</param>
    /// <param name="loss">The loss.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the book is changed.</returns>
    public Task ApplyImpairmentToTaxBookAsync(ManagedAsset asset, decimal loss, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asset);
        return ApplyImpairmentCoreAsync(asset, loss, cancellationToken);
    }

    private static decimal CostOf(ManagedAsset asset) => AssetFormat.Round2(asset.CapitalizedCost > 0m ? asset.CapitalizedCost : asset.AcquisitionCost);

    private static void ApplyCategoryFiscalParameters(AssetBook book, AssetCategory category)
    {
        if (category.FiscalDepreciationMethod is not null)
        {
            book.DepreciationMethod = category.FiscalDepreciationMethod;
        }

        if (category.FiscalRatePercent is > 0m)
        {
            book.RatePercent = category.FiscalRatePercent;
        }

        if (category.FiscalUsefulLifeYears is > 0)
        {
            book.UsefulLifeMonths = category.FiscalUsefulLifeYears.Value * 12;
            if (category.FiscalRatePercent is not > 0m)
            {
                book.RatePercent = null;
            }
        }

        if (category.FiscalProRataConvention is not null)
        {
            book.ProRataConvention = category.FiscalProRataConvention;
        }
    }

    private static void MirrorMaster(AssetBook book, ManagedAsset asset, AssetCategory? category)
    {
        book.DepreciationMethod = string.IsNullOrEmpty(asset.DepreciationMethod) ? "straight_line" : asset.DepreciationMethod;
        book.UsefulLifeMonths = Math.Max(1, asset.UsefulLifeMonths > 0 ? asset.UsefulLifeMonths : asset.UsefulLifeYears * 12);
        book.RatePercent = !string.Equals(book.DepreciationMethod, "straight_line", StringComparison.Ordinal) && asset.DepreciationRatePercent > 0m ? asset.DepreciationRatePercent : null;
        book.DecliningBalanceFactor = asset.DecliningBalanceFactor ?? category?.DecliningBalanceFactor;
        book.ProRataConvention = asset.ProRataConvention ?? category?.ProRataConvention ?? "monthly";
        book.DepreciationStartDate = asset.DepreciationStartDate ?? asset.InServiceDate ?? asset.CapitalizationDate;
        book.Cost = CostOf(asset);
        book.SalvageValue = asset.SalvageValue;
        book.DepreciableBase = asset.DepreciableBase;
        book.AccumulatedDepreciation = asset.AccumulatedDepreciation;
        book.NetBookValue = asset.CarryingAmount;
        book.TotalExpectedUnits = asset.TotalExpectedUnits;
        book.ConsumedUnits = asset.ConsumedUnits;
        book.IsFullyDepreciated = asset.IsFullyDepreciated;
    }

    private async Task<AssetBook> BookForCoreAsync(ManagedAsset asset, string ledger, bool persist, CancellationToken cancellationToken)
    {
        var key = (asset.Id, ledger);
        if (!_known.TryGetValue(key, out var book))
        {
            book = (await books.ListAsync(b => b.AssetId == asset.Id && b.LedgerType == ledger, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        }

        if (book is not null)
        {
            _known[key] = book;
            if (string.Equals(ledger, AssetLedgers.Statutory, StringComparison.Ordinal))
            {
                MirrorMaster(book, asset, await CategoryAsync(asset.CategoryId, cancellationToken).ConfigureAwait(false));
                if (persist)
                {
                    Save(book);
                }
            }

            return book;
        }

        book = await NewBookAsync(asset, ledger, cancellationToken).ConfigureAwait(false);
        if (persist)
        {
            await books.AddAsync(book, cancellationToken).ConfigureAwait(false);
            _ = _created.Add(book.Id);
            _known[key] = book;
        }

        return book;
    }

    private async Task<IReadOnlyList<AssetBook>> AllBooksCoreAsync(ManagedAsset asset, CancellationToken cancellationToken)
    {
        var stored = await books.ListAsync(b => b.AssetId == asset.Id, cancellationToken).ConfigureAwait(false);
        List<AssetBook> all = [];
        foreach (var book in stored)
        {
            all.Add(_known.TryGetValue((asset.Id, book.LedgerType), out var known) ? known : book);
        }

        var unsaved = _known.Where(pair => pair.Key.AssetId == asset.Id).Select(pair => pair.Value).Where(known => all.TrueForAll(b => b.Id != known.Id)).ToList();
        all.AddRange(unsaved);
        return [.. all.OrderBy(b => b.LedgerType, StringComparer.Ordinal)];
    }

    private async Task<IReadOnlyDictionary<string, BookShare>> DisposeShareCoreAsync(ManagedAsset asset, decimal fraction, CancellationToken cancellationToken)
    {
        // The statutory book is brought in line with the asset first: the master record is the authority of the civil values.
        _ = await BookForCoreAsync(asset, AssetLedgers.Statutory, persist: false, cancellationToken).ConfigureAwait(false);
        Dictionary<string, BookShare> shares = [with(StringComparer.Ordinal)];
        foreach (var book in await AllBooksCoreAsync(asset, cancellationToken).ConfigureAwait(false))
        {
            var cost = AssetFormat.Round2(book.Cost * fraction);
            var accumulated = AssetFormat.Round2(book.AccumulatedDepreciation * fraction);
            var netBookValue = AssetFormat.Round2(book.NetBookValue * fraction);
            shares[book.LedgerType] = new BookShare(cost, accumulated, netBookValue);
            book.Cost = AssetFormat.Round2(book.Cost - cost);
            book.SalvageValue = AssetFormat.Round2(book.SalvageValue - (book.SalvageValue * fraction));
            book.DepreciableBase = AssetFormat.Round2(book.DepreciableBase - (book.DepreciableBase * fraction));
            book.AccumulatedDepreciation = AssetFormat.Round2(book.AccumulatedDepreciation - accumulated);
            book.NetBookValue = AssetFormat.Round2(book.NetBookValue - netBookValue);
            book.IsFullyDepreciated = fraction >= 1m || book.IsFullyDepreciated;
            Save(book);
        }

        return shares;
    }

    private async Task AddCostCoreAsync(ManagedAsset asset, decimal amount, bool affectsTaxBook, int extendsUsefulLifeMonths, CancellationToken cancellationToken)
    {
        var category = await CategoryAsync(asset.CategoryId, cancellationToken).ConfigureAwait(false);
        foreach (var book in await AllBooksCoreAsync(asset, cancellationToken).ConfigureAwait(false))
        {
            if (string.Equals(book.LedgerType, AssetLedgers.Statutory, StringComparison.Ordinal))
            {
                MirrorMaster(book, asset, category);
                Save(book);
                continue;
            }

            if (string.Equals(book.LedgerType, AssetLedgers.Tax, StringComparison.Ordinal) && !affectsTaxBook)
            {
                continue;
            }

            book.Cost = AssetFormat.Round2(book.Cost + amount);
            book.DepreciableBase = AssetFormat.Round2(book.DepreciableBase + amount);
            book.NetBookValue = AssetFormat.Round2(book.NetBookValue + amount);
            book.IsFullyDepreciated = false;
            if (extendsUsefulLifeMonths > 0)
            {
                book.UsefulLifeMonths = Math.Max(1, book.UsefulLifeMonths + extendsUsefulLifeMonths);
            }

            Save(book);
        }
    }

    private async Task ApplyImpairmentCoreAsync(ManagedAsset asset, decimal lossAmount, CancellationToken cancellationToken)
    {
        var tax = await BookForCoreAsync(asset, AssetLedgers.Tax, persist: true, cancellationToken).ConfigureAwait(false);
        var loss = AssetFormat.Round2(Math.Max(0m, Math.Min(lossAmount, tax.NetBookValue)));
        if (loss <= 0m)
        {
            return;
        }

        var newNetBookValue = AssetFormat.Round2(tax.NetBookValue - loss);
        tax.NetBookValue = newNetBookValue;
        tax.DepreciableBase = AssetFormat.Round2(Math.Max(0m, newNetBookValue - tax.SalvageValue));
        tax.ImpairmentLossTotal = AssetFormat.Round2(tax.ImpairmentLossTotal + loss);
        tax.IsFullyDepreciated = newNetBookValue <= tax.SalvageValue;
        Save(tax);
    }

    private async Task<AssetCategory?> CategoryAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!_categories.TryGetValue(id, out var category))
        {
            category = await categories.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            _categories[id] = category;
        }

        return category;
    }

    private async Task<AssetBook> NewBookAsync(ManagedAsset asset, string ledger, CancellationToken cancellationToken)
    {
        var category = await CategoryAsync(asset.CategoryId, cancellationToken).ConfigureAwait(false);
        var book = new AssetBook
        {
            AssetId = asset.Id,
            LedgerType = ledger,
            PostsToGl = string.Equals(ledger, AssetLedgers.Statutory, StringComparison.Ordinal),
            SwitchToStraightLine = true,
        };
        book.AssignTenant(asset.TenantId);
        MirrorMaster(book, asset, category);
        if (string.Equals(ledger, AssetLedgers.Statutory, StringComparison.Ordinal))
        {
            book.FiscalRegime = "civil_linear";
            return book;
        }

        var cost = CostOf(asset);
        book.AccumulatedDepreciation = 0m;
        book.NetBookValue = cost;
        book.DepreciableBase = AssetFormat.Round2(Math.Max(0m, cost - book.SalvageValue));
        book.ConsumedUnits = 0m;
        book.IsFullyDepreciated = false;
        book.LastPeriodCode = null;
        if (!string.Equals(ledger, AssetLedgers.Tax, StringComparison.Ordinal))
        {
            return book;
        }

        if (category is not null)
        {
            ApplyCategoryFiscalParameters(book, category);
        }

        var fiscalRate = asset.FiscalRateId is { } rateId ? await rates.GetByIdAsync(rateId, cancellationToken).ConfigureAwait(false) : null;
        if (fiscalRate is not null)
        {
            ApplyFiscalRate(book, fiscalRate, asset.ImmediateExpensingApplied, preferredRegime: null);
        }
        else if (asset.ImmediateExpensingApplied)
        {
            book.FiscalRegime = "ch_afc_immediate";
            book.DepreciationMethod = "immediate_expensing";
            book.ImmediateExpensing = true;
        }

        return book;
    }
}
