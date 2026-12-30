// <copyright file="DepreciationEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Books;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.AssetManagement.Depreciation;
using FatturaFacile.Application.AssetManagement.Lifecycle;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>
/// Depreciation runs over the parallel books (Laravel "DepreciationEngineService"). There is one run per tenant, period, period type and
/// ledger; each asset book is charged at most once per period, in chronological order, and only the statutory book posts to the general
/// ledger, on the last day of the period. Assets that an approval workflow locks are skipped and listed in the summary of the run. The audit
/// ledger and the domain events of Laravel are not ported. Callers run inside a transaction and save the changes.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="runs">The depreciation runs.</param>
/// <param name="schedules">The depreciation schedules.</param>
/// <param name="books">The book keeper.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="user">The acting user.</param>
/// <param name="clock">The clock.</param>
public sealed class DepreciationEngine(
    IRepository<ManagedAsset> assets,
    IRepository<DepreciationRun> runs,
    IRepository<DepreciationSchedule> schedules,
    AssetBookKeeper books,
    AssetLedgerPoster poster,
    ICurrentUserService user,
    IDateTimeProvider clock)
{
    /// <summary>Gets the statuses of an asset that depreciate; an asset under maintenance keeps depreciating.</summary>
    public static IReadOnlyList<string> DepreciableStatuses { get; } =
        [AssetStatuses.Capitalized, AssetStatuses.Commissioned, AssetStatuses.InService, AssetStatuses.Active, AssetStatuses.Revalued, AssetStatuses.Impaired, AssetStatuses.UnderMaintenance];

    /// <summary>Depreciates every depreciable asset for a period and ledger.</summary>
    /// <param name="request">The parameters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run, added to the unit of work and not saved, with the journal entries it posted.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The period is wrong, or the ledger was depreciated for it already.</exception>
    public Task<DepreciationRunOutcome> ExecuteAsync(DepreciationRunRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ExecuteCoreAsync(request, cancellationToken);
    }

    /// <summary>Shows what a run would charge to every depreciable asset, without writing anything.</summary>
    /// <param name="request">The parameters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The simulation.</returns>
    public Task<DepreciationSimulationDto> SimulateAsync(DepreciationRunRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SimulateCoreAsync(request, cancellationToken);
    }

    /// <summary>Posts the unposted charges of a statutory run to the general ledger.</summary>
    /// <param name="run">The run, tracked by the unit of work.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the entries are prepared and the run is marked posted.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The run is not statutory or is posted already.</exception>
    public Task PostToLedgerAsync(DepreciationRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return PostToLedgerCoreAsync(run, cancellationToken);
    }

    private static bool OutsideCategory(ManagedAsset asset, Guid? category) => category is { } wanted && asset.CategoryId != wanted;

    private static DepreciationPeriod ParsePeriod(string code, string type) =>
        DepreciationPeriod.TryParse(code, type) ?? throw AssetManagementErrors.InvalidDepreciationPeriod(code, type);

    private static string Snapshot(AssetBook book) => JsonSerializer.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal)
    {
        ["method"] = book.DepreciationMethod,
        ["fiscal_regime"] = book.FiscalRegime,
        ["first_year_half_rate"] = book.FirstYearHalfRate,
        ["immediate_expensing"] = book.ImmediateExpensing,
        ["switch_to_straight_line"] = book.SwitchToStraightLine,
        ["useful_life_months"] = book.UsefulLifeMonths,
        ["rate_percent"] = book.RatePercent,
        ["declining_balance_factor"] = book.DecliningBalanceFactor,
        ["pro_rata_convention"] = book.ProRataConvention,
        ["depreciation_start_date"] = book.DepreciationStartDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        ["depreciable_base"] = book.DepreciableBase,
        ["salvage_value"] = book.SalvageValue,
        ["pro_memoria_value"] = book.ProMemoriaValue,
    });

    private async Task<DepreciationRunOutcome> ExecuteCoreAsync(DepreciationRunRequest request, CancellationToken cancellationToken)
    {
        var ledger = AssetLedgers.Normalize(request.LedgerType);
        var period = ParsePeriod(request.PeriodCode, request.PeriodType);
        var postsToLedger = request.AutoPostToGl && string.Equals(ledger, AssetLedgers.Statutory, StringComparison.Ordinal);
        var periodCode = request.PeriodCode;
        var periodType = period.Type;
        if (await runs.AnyAsync(r => r.PeriodCode == periodCode && r.PeriodType == periodType && r.LedgerType == ledger, cancellationToken).ConfigureAwait(false))
        {
            throw AssetManagementErrors.DepreciationRunExists(periodCode, ledger);
        }

        await EnsureNoOverlapAsync(ledger, period, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var run = new DepreciationRun
        {
            RunNumber = AssetNumbering.Dated("DEPR-RUN", now),
            PeriodCode = periodCode,
            PeriodType = periodType,
            LedgerType = ledger,
            Status = "running",
            ExecutedByUserId = user.UserId,
            ExecutedAt = now,
        };
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        var lastEnds = await LastScheduledEndsAsync(ledger, cancellationToken).ConfigureAwait(false);
        var processed = 0;
        var total = 0m;
        List<string> skippedLocked = [];
        var skippedAlready = 0;
        List<Guid> journals = [];
        foreach (var asset in await DepreciableAssetsAsync(request.SingleAssetId, ledger, cancellationToken).ConfigureAwait(false))
        {
            if (asset.IsLocked)
            {
                skippedLocked.Add(asset.AssetNumber);
                continue;
            }

            if (lastEnds.TryGetValue(asset.Id, out var lastEnd) && lastEnd >= period.Start)
            {
                skippedAlready++;
                continue;
            }

            var units = request.UnitsProduced.TryGetValue(asset.Id, out var produced) ? produced : 0m;
            var schedule = await ChargeAsync(asset, run, period, ledger, units, postsToLedger, cancellationToken).ConfigureAwait(false);
            if (schedule.JournalEntryId is { } entry)
            {
                journals.Add(entry);
            }

            if (schedule.DepreciationAmount > 0m)
            {
                processed++;
                total += schedule.DepreciationAmount;
            }
        }

        total = AssetFormat.Round2(total);
        run.AssetsProcessedCount = processed;
        run.TotalDepreciationAmount = total;
        run.Status = postsToLedger ? "posted" : "calculated";
        run.PostedAt = postsToLedger ? now : null;
        run.SummaryMetricsJson = JsonSerializer.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["period_code"] = period.Code,
            ["period_type"] = period.Type,
            ["ledger_type"] = ledger,
            ["period_start"] = period.Start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["period_end"] = period.End.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["assets_processed"] = processed,
            ["total_depreciation"] = AssetFormat.Money(total),
            ["skipped_locked_assets"] = skippedLocked,
            ["skipped_already_depreciated"] = skippedAlready,
        });
        return new DepreciationRunOutcome(run, journals);
    }

    private async Task<DepreciationSchedule> ChargeAsync(ManagedAsset asset, DepreciationRun run, DepreciationPeriod period, string ledger, decimal units, bool postsToLedger, CancellationToken cancellationToken)
    {
        var book = await books.BookForAsync(asset, ledger, persist: true, cancellationToken).ConfigureAwait(false);
        var charge = asset.IsDepreciable && !book.IsFullyDepreciated ? BookDepreciationCalculator.PeriodCharge(book, period, units) : 0m;
        var opening = AssetFormat.Round2(book.NetBookValue);
        var closing = AssetFormat.Round2(opening - charge);
        var accumulated = AssetFormat.Round2(book.AccumulatedDepreciation + charge);
        var fullyDepreciated = closing <= BookDepreciationCalculator.FloorValue(book) && book.DepreciationStartDate is not null;
        var schedule = new DepreciationSchedule
        {
            AssetId = asset.Id,
            RunId = run.Id,
            LedgerType = ledger,
            PeriodCode = period.Code,
            PeriodType = period.Type,
            DepreciationMethod = book.DepreciationMethod,
            OpeningBookValue = opening,
            DepreciationAmount = charge,
            ClosingBookValue = closing,
            AccumulatedDepreciation = accumulated,
            UnitsProduced = AssetFormat.Round2(units),
            Status = "calculated",
            CalculatedAt = clock.UtcNow,
            CalculationSnapshotJson = Snapshot(book),
        };
        schedule.AssignTenant(asset.TenantId);
        await schedules.AddAsync(schedule, cancellationToken).ConfigureAwait(false);
        book.AccumulatedDepreciation = accumulated;
        book.NetBookValue = closing;
        book.ConsumedUnits = AssetFormat.Round2(book.ConsumedUnits + units);
        book.LastPeriodCode = period.Code;
        book.IsFullyDepreciated = fullyDepreciated;
        books.Save(book);
        if (string.Equals(ledger, AssetLedgers.Statutory, StringComparison.Ordinal))
        {
            asset.AccumulatedDepreciation = book.AccumulatedDepreciation;
            asset.CarryingAmount = book.NetBookValue;
            asset.ConsumedUnits = book.ConsumedUnits;
            asset.IsFullyDepreciated = book.IsFullyDepreciated;
            asset.LastDepreciationDate = period.End;
            assets.Update(asset);
        }

        if (postsToLedger && book.PostsToGl && charge > 0m)
        {
            _ = await poster.PostDepreciationAsync(schedule, asset, cancellationToken).ConfigureAwait(false);
        }

        return schedule;
    }

    private async Task<DepreciationSimulationDto> SimulateCoreAsync(DepreciationRunRequest request, CancellationToken cancellationToken)
    {
        var ledger = AssetLedgers.Normalize(request.LedgerType);
        var period = ParsePeriod(request.PeriodCode, request.PeriodType);
        var lastEnds = await LastScheduledEndsAsync(ledger, cancellationToken).ConfigureAwait(false);
        List<DepreciationSimulationLineDto> lines = [];
        var total = 0m;
        foreach (var asset in await DepreciableAssetsAsync(request.SingleAssetId, ledger, cancellationToken).ConfigureAwait(false))
        {
            if (asset.IsLocked || OutsideCategory(asset, request.CategoryId) || (lastEnds.TryGetValue(asset.Id, out var lastEnd) && lastEnd >= period.Start))
            {
                continue;
            }

            var book = await books.BookForAsync(asset, ledger, persist: false, cancellationToken).ConfigureAwait(false);
            var units = request.UnitsProduced.TryGetValue(asset.Id, out var produced) ? produced : 0m;
            var charge = book.IsFullyDepreciated ? 0m : BookDepreciationCalculator.PeriodCharge(book, period, units);
            if (charge <= 0m)
            {
                continue;
            }

            total += charge;
            lines.Add(new DepreciationSimulationLineDto
            {
                AssetId = asset.Id,
                AssetNumber = asset.AssetNumber,
                Name = asset.Name,
                DepreciationMethod = book.DepreciationMethod,
                OpeningBookValue = AssetFormat.Money(book.NetBookValue),
                DepreciationAmount = AssetFormat.Money(charge),
                ClosingBookValue = AssetFormat.Money(book.NetBookValue - charge),
            });
        }

        return new DepreciationSimulationDto
        {
            PeriodCode = period.Code,
            PeriodType = period.Type,
            LedgerType = ledger,
            AssetsCount = lines.Count,
            TotalDepreciationAmount = AssetFormat.Money(total),
            Lines = lines,
        };
    }

    private async Task PostToLedgerCoreAsync(DepreciationRun run, CancellationToken cancellationToken)
    {
        if (!string.Equals(run.LedgerType, AssetLedgers.Statutory, StringComparison.Ordinal))
        {
            throw AssetManagementErrors.RunNotStatutory();
        }

        if (string.Equals(run.Status, "posted", StringComparison.Ordinal))
        {
            throw AssetManagementErrors.RunAlreadyPosted(run.RunNumber);
        }

        var runId = run.Id;
        var posted = 0;
        foreach (var schedule in await schedules.ListAsync(s => s.RunId == runId && s.JournalEntryId == null, cancellationToken).ConfigureAwait(false))
        {
            var asset = await assets.GetByIdAsync(schedule.AssetId, cancellationToken).ConfigureAwait(false);
            if (asset is null || schedule.DepreciationAmount <= 0m)
            {
                continue;
            }

            if (await poster.PostDepreciationAsync(schedule, asset, cancellationToken).ConfigureAwait(false) is not null)
            {
                schedules.Update(schedule);
                posted++;
            }
        }

        var metrics = string.IsNullOrWhiteSpace(run.SummaryMetricsJson) ? [] : JsonNode.Parse(run.SummaryMetricsJson) as JsonObject ?? [];
        metrics["gl_entries_posted_count"] = posted;
        run.Status = "posted";
        run.PostedAt = clock.UtcNow;
        run.SummaryMetricsJson = metrics.ToJsonString();
        runs.Update(run);
    }

    private async Task<IReadOnlyList<ManagedAsset>> DepreciableAssetsAsync(Guid? singleAssetId, string ledger, CancellationToken cancellationToken)
    {
        var statuses = DepreciableStatuses.ToArray();

        // The flag of the master speaks of the statutory book; the other books go on until their own values are used up
        var statutory = string.Equals(ledger, AssetLedgers.Statutory, StringComparison.Ordinal);
        var rows = await assets.ListAsync(a => statuses.Contains(a.Status) && a.IsDepreciable && (!statutory || !a.IsFullyDepreciated), cancellationToken).ConfigureAwait(false);
        return [.. rows.Where(a => singleAssetId is null || a.Id == singleAssetId).OrderBy(a => a.Id)];
    }

    private async Task<Dictionary<Guid, DateOnly>> LastScheduledEndsAsync(string ledger, CancellationToken cancellationToken)
    {
        Dictionary<Guid, DateOnly> ends = [];
        foreach (var row in await schedules.ListAsync(s => s.LedgerType == ledger, cancellationToken).ConfigureAwait(false))
        {
            if (DepreciationPeriod.TryParse(row.PeriodCode, row.PeriodType) is { } period && (!ends.TryGetValue(row.AssetId, out var known) || period.End > known))
            {
                ends[row.AssetId] = period.End;
            }
        }

        return ends;
    }

    private async Task EnsureNoOverlapAsync(string ledger, DepreciationPeriod period, CancellationToken cancellationToken)
    {
        var type = period.Type;
        foreach (var other in await runs.ListAsync(r => r.LedgerType == ledger && r.PeriodType != type, cancellationToken).ConfigureAwait(false))
        {
            if (DepreciationPeriod.TryParse(other.PeriodCode, other.PeriodType) is { } existing && existing.Start <= period.End && existing.End >= period.Start)
            {
                throw AssetManagementErrors.DepreciationRunOverlaps(other.PeriodType, other.PeriodCode, period.Code);
            }
        }
    }
}
