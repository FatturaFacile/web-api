// <copyright file="GroupRunStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Replaces what the previous run stored with the outcome of a new one.</summary>
/// <param name="runs">The translations.</param>
/// <param name="journals">The journals.</param>
/// <param name="lines">The journal lines.</param>
/// <param name="schedules">The goodwill schedules.</param>
/// <param name="lots">The lots.</param>
/// <param name="journalViews">The account names.</param>
/// <param name="translator">The dictionary.</param>
public sealed class GroupRunStore(
    IRepository<CurrencyTranslationRun> runs,
    IRepository<EliminationJournal> journals,
    IRepository<EliminationJournalLine> lines,
    IRepository<GoodwillSchedule> schedules,
    IRepository<InventoryProfitLot> lots,
    GroupJournalViews journalViews,
    ITranslator translator)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Reads the stored rows of a translation.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The rows.</returns>
    public static IReadOnlyList<TranslationLineDto> ReadLines(string json) =>
        string.IsNullOrEmpty(json) ? [] : JsonSerializer.Deserialize<List<TranslationLineDto>>(json, JsonOptions) ?? [];

    /// <summary>Reads the stored rows with the group account and the tag.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The rows.</returns>
    public static IReadOnlyList<GroupStoredLine> ReadStoredLines(string json) =>
        string.IsNullOrEmpty(json) ? [] : JsonSerializer.Deserialize<List<GroupStoredLine>>(json, JsonOptions) ?? [];

    /// <summary>Stores a run; the caller saves.</summary>
    /// <param name="perimeter">The perimeter.</param>
    /// <param name="result">The outcome of the engine.</param>
    /// <param name="translateOnly">Whether only the translations are stored.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The number of journals stored.</returns>
    public Task<int> ReplaceAsync(GroupPerimeter perimeter, GroupEngineResult result, bool translateOnly, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(perimeter);
        ArgumentNullException.ThrowIfNull(result);
        return ReplaceCoreAsync(perimeter, result, translateOnly, cancellationToken);
    }

    private static string LinesJson(IReadOnlyList<GroupTranslatedLine> rows) => JsonSerializer.Serialize(
        rows.Select(l => new GroupStoredLine
        {
            AccountCode = l.AccountCode,
            GroupAccountCode = l.GroupCode,
            IcTag = l.IcTag,
            Nature = l.Nature,
            LocalBalance = GroupMath.Text(l.Local),
            RateTypeApplied = l.RateType,
            Rate = l.Rate.ToString("0.00000000", System.Globalization.CultureInfo.InvariantCulture),
            TranslatedBalance = GroupMath.Text(l.Translated),
        }),
        JsonOptions);

    private async Task<int> ReplaceCoreAsync(GroupPerimeter perimeter, GroupEngineResult result, bool translateOnly, CancellationToken cancellationToken)
    {
        var reasons = await ClearAsync(perimeter.Id, translateOnly, cancellationToken).ConfigureAwait(false);
        foreach (var translation in result.Translations)
        {
            await runs.AddAsync(
                new CurrencyTranslationRun
                {
                    PerimeterId = perimeter.Id,
                    NodeId = translation.NodeId,
                    LocalCurrency = translation.LocalCurrency,
                    PresentationCurrency = translation.PresentationCurrency,
                    ClosingRate = translation.Rates.Closing,
                    AverageRate = translation.Rates.Average,
                    HistoricalRate = translation.Rates.Historical,
                    OpeningRate = translation.Rates.Opening,
                    AssetsTranslated = translation.Assets,
                    LiabilitiesTranslated = translation.Liabilities,
                    EquityTranslated = translation.Equity,
                    NetIncomeTranslated = translation.NetIncome,
                    NetAssetsClosing = translation.NetAssetsClosing,
                    Cta = translation.Cta,
                    LinesJson = LinesJson(translation.Lines),
                    OpeningLinesJson = LinesJson(translation.OpeningLines),
                },
                cancellationToken).ConfigureAwait(false);
        }

        if (translateOnly)
        {
            return 0;
        }

        var sequence = 0;
        foreach (var draft in result.Journals)
        {
            sequence++;
            await AddJournalAsync(perimeter, draft, sequence, cancellationToken).ConfigureAwait(false);
        }

        await AddSchedulesAsync(perimeter.Id, result, reasons, cancellationToken).ConfigureAwait(false);
        var amounts = result.Lots.ToDictionary(l => l.Id);
        foreach (var lot in await lots.ListAsync(l => l.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false))
        {
            if (amounts.TryGetValue(lot.Id, out var amount))
            {
                lot.UpiAmount = amount.Upi;
                lot.DtaAmount = amount.Dta;
                lot.DepreciationAdjustment = amount.Depreciation;
                lots.Update(lot);
            }
        }

        return sequence;
    }

    private async Task<Dictionary<(Guid NodeId, int Year), string>> ClearAsync(Guid perimeterId, bool translateOnly, CancellationToken cancellationToken)
    {
        foreach (var run in await runs.ListAsync(r => r.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false))
        {
            runs.Remove(run);
        }

        var automatic = await journals.ListAsync(j => j.PerimeterId == perimeterId && j.IsAutomatic, cancellationToken).ConfigureAwait(false);
        Guid[] ids = [.. automatic.Select(j => j.Id)];
        foreach (var line in await lines.ListAsync(l => ids.Contains(l.JournalId), cancellationToken).ConfigureAwait(false))
        {
            lines.Remove(line);
        }

        foreach (var journal in automatic)
        {
            journals.Remove(journal);
        }

        // A translation alone does not rebuild the schedules, so they and their write-downs stay.
        var reasons = new Dictionary<(Guid NodeId, int Year), string>();
        if (translateOnly)
        {
            return reasons;
        }

        foreach (var row in await schedules.ListAsync(s => s.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false))
        {
            if (row.ImpairmentReason is { } reason)
            {
                reasons[(row.NodeId, row.FiscalYear)] = reason;
            }

            schedules.Remove(row);
        }

        return reasons;
    }

    private async Task<string> DescriptionAsync(GroupJournalDraft draft, CancellationToken cancellationToken)
    {
        var key = "CONS.JOURNAL." + draft.DescriptionKey;
        var text = await translator.TranslateAsync(key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? key;
        foreach (var (name, value) in draft.Parameters)
        {
            text = text.Replace("{" + name + "}", value, StringComparison.Ordinal);
        }

        return text.Length > 500 ? text[..500] : text;
    }

    private async Task AddJournalAsync(GroupPerimeter perimeter, GroupJournalDraft draft, int sequence, CancellationToken cancellationToken)
    {
        var journal = new EliminationJournal
        {
            PerimeterId = perimeter.Id,
            Number = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"ELIM-{perimeter.FiscalYear}-{sequence:0000}"),
            Phase = draft.Phase,
            Description = await DescriptionAsync(draft, cancellationToken).ConfigureAwait(false),
            DescriptionKey = "CONS.JOURNAL." + draft.DescriptionKey,
            DescriptionParamsJson = draft.Parameters.Count == 0 ? null : JsonSerializer.Serialize(draft.Parameters),
            IsAutomatic = true,
            NodeId = draft.NodeId,
        };
        await journals.AddAsync(journal, cancellationToken).ConfigureAwait(false);
        var number = 0;
        foreach (var line in draft.Lines.Where(l => l.Amount != 0m))
        {
            number++;
            await lines.AddAsync(
                new EliminationJournalLine
                {
                    PerimeterId = perimeter.Id,
                    JournalId = journal.Id,
                    LineNo = number,
                    AccountCode = line.AccountCode,
                    AccountName = await journalViews.AccountNameAsync(line.AccountCode, cancellationToken).ConfigureAwait(false),
                    NodeId = line.NodeId,
                    CounterpartyNodeId = line.CounterpartyNodeId,
                    Debit = Math.Max(0m, line.Amount),
                    Credit = Math.Max(0m, -line.Amount),
                    FxRate = line.FxRate,
                    Formula = line.Formula is { Length: > 500 } formula ? formula[..500] : line.Formula,
                    SourceRef = line.SourceRef,
                    IsVariance = line.IsVariance,
                },
                cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task AddSchedulesAsync(Guid perimeterId, GroupEngineResult result, Dictionary<(Guid NodeId, int Year), string> reasons, CancellationToken cancellationToken)
    {
        foreach (var (nodeId, plan) in result.Schedules)
        {
            foreach (var row in plan.Rows)
            {
                var schedule = new GoodwillSchedule
                {
                    PerimeterId = perimeterId,
                    NodeId = nodeId,
                    FiscalYear = row.FiscalYear,
                    Kind = plan.Kind,
                    InitialDifference = plan.InitialDifference,
                    FairValueStepup = plan.FairValueStepUp,
                    Opening = row.Opening,
                    Amortization = row.Amortization,
                    Impairment = row.Impairment,
                    AccumulatedAmortization = row.Accumulated,
                    NetBookValue = row.NetBookValue,
                    ImpairmentReason = reasons.GetValueOrDefault((nodeId, row.FiscalYear)),
                };
                await schedules.AddAsync(schedule, cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
