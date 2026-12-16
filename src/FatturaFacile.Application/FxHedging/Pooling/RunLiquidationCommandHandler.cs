// <copyright file="RunLiquidationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Accounting;
using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>
/// Handles <see cref="RunLiquidationCommand"/> (Laravel "LiquidateQuarterlyCashPoolInterestHandler"). Per participant the Hamburg statement of the quarter
/// gives the credit and debit numbers and the interest; the net interest is a credit note (the pool owes the participant) or a debit note (the
/// participant owes the pool). Interest paid across the border bears the withholding tax of the payer jurisdiction (Italy: 26% to non-residents, nil for
/// associated companies under the EU directive / EU-CH agreement; Switzerland: none on arm's length interest). Every rate is validated against the ESTV
/// safe harbour on the average principal of the quarter: a breach is a warning with the withholding tax at risk (35% on the hidden distribution) in the
/// note and the audit trail, or refuses the liquidation (422) when the enforcement is "block". The posted liquidation capitalises the interest on the
/// intercompany current account from the first day of the next quarter and books the entry in the general ledger.
/// </summary>
/// <param name="reader">The pool reader.</param>
/// <param name="statements">The statement builder.</param>
/// <param name="checker">The safe harbour checker.</param>
/// <param name="strategies">The accounting strategies.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="liquidations">The liquidations.</param>
/// <param name="lines">The notes of the liquidations.</param>
/// <param name="ledger">The intercompany ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RunLiquidationCommandHandler(
    CashPoolReader reader,
    FxScalarStatementBuilder statements,
    FxSafeHarbourChecker checker,
    FxAccountingStrategies strategies,
    FxLedgerPoster poster,
    IRepository<FxCashPoolLiquidation> liquidations,
    IRepository<FxCashPoolLiquidationLine> lines,
    IRepository<FxCashPoolScalarEntry> ledger,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    IMapper mapper) : IRequestHandler<RunLiquidationCommand, LiquidationResultDto>
{
    /// <summary>The source type of the journal entries of the liquidations.</summary>
    public const string SourceType = "fx_cash_pool_liquidation";

    private const string SubjectType = "cash_pool_participant";
    private const string Lending = "lending";
    private const string Borrowing = "borrowing";
    private const decimal Hundred = 100m;
    private const decimal DaysOfYear = 365m;
    private const int MonthsOfQuarter = 3;

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <inheritdoc/>
    public Task<LiquidationResultDto> Handle(RunLiquidationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static bool IsBreach(FxSafeHarbourVerdict verdict) => string.Equals(verdict.Status, FxSafeHarbourStatuses.Breach, StringComparison.Ordinal);

    private static void Book(List<FxPostingLine> entryLines, IReadOnlyDictionary<string, Guid> accounts, LiquidationDraft draft, string description)
    {
        var net = draft.Statement.Result.NetInterest;
        var tax = draft.Withholding.Amount;
        var amount = Math.Abs(net);
        var intercompany = draft.Participant.IntercompanyCurrentAccountId!.Value;
        if (net < 0m)
        {
            // The participant owes the pool: interest income of the pool, less the tax the participant withheld.
            entryLines.Add(new FxPostingLine(intercompany, FxFormat.Money(amount - tax), 0m, description));
            if (tax > 0m)
            {
                entryLines.Add(new FxPostingLine(accounts[FxAccountRoles.WithholdingTaxReceivable], tax, 0m, description));
            }

            entryLines.Add(new FxPostingLine(accounts[FxAccountRoles.InterestIncomeIntercompany], 0m, FxFormat.Money(amount), description));
            return;
        }

        // The pool owes the participant: interest expense of the pool, the tax withheld is a payable to the tax authority.
        entryLines.Add(new FxPostingLine(accounts[FxAccountRoles.InterestExpenseIntercompany], FxFormat.Money(amount), 0m, description));
        entryLines.Add(new FxPostingLine(intercompany, 0m, FxFormat.Money(amount - tax), description));
        if (tax > 0m)
        {
            entryLines.Add(new FxPostingLine(accounts[FxAccountRoles.WithholdingTaxPayable], 0m, tax, description));
        }
    }

    private async Task<LiquidationResultDto> HandleCoreAsync(RunLiquidationCommand request, CancellationToken cancellationToken)
    {
        var year = request.Year.Value!.Value;
        var quarter = request.Quarter.Value!.Value;
        var simulate = request.Simulate.Value ?? false;
        var pool = await reader.FindAsync(request.PoolId, cancellationToken).ConfigureAwait(false);
        var start = new DateOnly(year, ((quarter - 1) * MonthsOfQuarter) + 1, 1);
        var end = start.AddMonths(MonthsOfQuarter).AddDays(-1);
        var poolId = pool.Id;
        if (!simulate && await liquidations.AnyAsync(l => l.PoolId == poolId && l.FiscalYear == year && l.Quarter == quarter && l.Status == FxLiquidationStatuses.Posted, cancellationToken).ConfigureAwait(false))
        {
            throw FxHedgingErrors.LiquidationAlreadyPosted();
        }

        if (!simulate && await reader.HasMovementAfterAsync(pool.Id, end, cancellationToken).ConfigureAwait(false))
        {
            throw FxHedgingErrors.LiquidationBeforeLastMovement();
        }

        var period = new LiquidationPeriod(year, quarter, start, end);
        var drafts = await DraftsAsync(pool, period, cancellationToken).ConfigureAwait(false);
        if (drafts.Count == 0)
        {
            throw FxHedgingErrors.LiquidationNothingToSettle();
        }

        var credit = drafts.Sum(d => d.Statement.Result.CreditInterest);
        var debit = drafts.Sum(d => d.Statement.Result.DebitInterest);
        var breaches = drafts.SelectMany(d => d.Verdicts.Where(v => IsBreach(v.Value)).Select(v => (Draft: d, Leg: v.Key, Verdict: v.Value))).ToList();
        var block = request.BlockOnBreach.Value ?? string.Equals(pool.SafeHarbourEnforcement, FxSafeHarbourEnforcements.Block, StringComparison.Ordinal);
        Guid? liquidationId = null;
        Guid? journalId = null;
        if (!simulate)
        {
            foreach (var (draft, leg, verdict) in breaches)
            {
                var detail = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["pool_id"] = pool.Id,
                    ["leg"] = leg,
                    ["event"] = "quarterly_liquidation",
                    ["period"] = Day(start) + "/" + Day(end),
                };
                _ = await checker.RecordAsync(SubjectType, draft.Participant.Id, verdict, block, detail, cancellationToken).ConfigureAwait(false);
            }

            // The audit trail stays whatever happens next: the findings are saved before the liquidation is refused or fails.
            if (breaches.Count > 0)
            {
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }

            if (block && breaches.Count > 0)
            {
                throw FxHedgingErrors.SafeHarbourBreachBlocked(breaches.Select(b => b.Draft.Participant.Id).Distinct().Count());
            }

            (liquidationId, journalId) = await PersistAsync(pool, period, drafts, new LiquidationTotals(credit, debit, breaches.Count), cancellationToken).ConfigureAwait(false);
        }

        return new LiquidationResultDto
        {
            LiquidationId = liquidationId,
            JournalEntryId = journalId,
            PoolId = pool.Id,
            Year = year,
            Quarter = quarter,
            PeriodStart = start,
            PeriodEnd = end,
            Simulated = simulate,
            Status = simulate ? FxLiquidationStatuses.Simulated : FxLiquidationStatuses.Posted,
            Currency = pool.Currency,
            Lines = [.. drafts.Select(ToNote)],
            Totals = new LiquidationTotalsDto { CreditInterest = FxFormat.Money(credit), DebitInterest = FxFormat.Money(debit), NetInterest = FxFormat.Money(credit - debit) },
            SafeHarbourBreaches = breaches.Count,
        };
    }

    private async Task<IReadOnlyList<LiquidationDraft>> DraftsAsync(FxCashPool pool, LiquidationPeriod period, CancellationToken cancellationToken)
    {
        var participants = await reader.ParticipantsAsync(pool.Id, activeOnly: false, cancellationToken).ConfigureAwait(false);
        var holdingJurisdiction = await reader.CompanyJurisdictionAsync(pool.GroupHoldingCompanyId, cancellationToken).ConfigureAwait(false);
        var drafts = new List<LiquidationDraft>();
        foreach (var participant in participants)
        {
            var statement = await statements.BuildAsync(pool, participant, period.Start, period.End, cancellationToken).ConfigureAwait(false);
            if (statement.Result.CreditorNumbers == 0m && statement.Result.DebtorNumbers == 0m)
            {
                continue;
            }

            var net = statement.Result.NetInterest;
            var verdicts = await VerdictsAsync(pool, participant, statement.Result, period, cancellationToken).ConfigureAwait(false);
            drafts.Add(new LiquidationDraft(
                participant,
                statement,
                net < 0m ? FxLiquidationStatuses.DebitNote : FxLiquidationStatuses.CreditNote,
                string.Create(CultureInfo.InvariantCulture, $"ICN-{pool.PoolCode}-{period.Year}Q{period.Quarter}-{drafts.Count + 1:00}"),
                Withholding(participant, holdingJurisdiction, net),
                FxPoolCompliance.Worst(verdicts.Values.Select(v => v.Status)),
                verdicts));
        }

        return drafts;
    }

    /// <summary>Gets the safe harbour verdict of each leg that carried a balance in the quarter, on its average principal.</summary>
    /// <param name="pool">The pool.</param>
    /// <param name="participant">The participant.</param>
    /// <param name="result">The statement of the quarter.</param>
    /// <param name="period">The quarter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verdict of each leg, by leg.</returns>
    private async Task<IReadOnlyDictionary<string, FxSafeHarbourVerdict>> VerdictsAsync(
        FxCashPool pool,
        FxCashPoolParticipant participant,
        FxScalarResult result,
        LiquidationPeriod period,
        CancellationToken cancellationToken)
    {
        var days = period.Days;
        var fraction = days / DaysOfYear;
        var verdicts = new Dictionary<string, FxSafeHarbourVerdict>(StringComparer.Ordinal);
        foreach (var (leg, numbers, sign) in new[] { (Lending, result.CreditorNumbers, 1m), (Borrowing, result.DebtorNumbers, -1m) })
        {
            if (numbers == 0m)
            {
                continue;
            }

            var average = numbers * Hundred / days;
            var check = await checker.CheckLegAsync(pool, participant, sign * average, fraction, period.End, cancellationToken).ConfigureAwait(false);
            if (check is not null)
            {
                verdicts[leg] = check.Verdict;
            }
        }

        return verdicts;
    }

    /// <summary>Gets the withholding tax on the net interest: the payer is the pool (holding) for a credit note and the participant for a debit note.</summary>
    /// <param name="participant">The participant.</param>
    /// <param name="holdingJurisdiction">The country of the holding.</param>
    /// <param name="net">The net interest.</param>
    /// <returns>The withholding tax.</returns>
    private FxWithholding Withholding(FxCashPoolParticipant participant, string holdingJurisdiction, decimal net)
    {
        var gross = Math.Abs(net);
        var participantJurisdiction = participant.Jurisdiction.ToUpperInvariant();
        var creditNote = net >= 0m;
        var payer = creditNote ? holdingJurisdiction : participantJurisdiction;
        var payee = creditNote ? participantJurisdiction : holdingJurisdiction;
        return gross == 0m || !FxAccountingStrategies.Supports(payer)
            ? new FxWithholding(0m, 0m, "no_withholding")
            : strategies.ForJurisdiction(payer).WithholdingOnIntercompanyInterest(gross, payee, associatedCompany: true);
    }

    private LiquidationNoteDto ToNote(LiquidationDraft draft) => new()
    {
        ParticipantId = draft.Participant.Id,
        NoteType = draft.NoteType,
        NoteNumber = draft.NoteNumber,
        CreditorNumbers = draft.Statement.Result.CreditorNumbers,
        DebtorNumbers = draft.Statement.Result.DebtorNumbers,
        CreditRate = draft.Statement.CreditRate,
        DebitRate = draft.Statement.DebitRate,
        CreditInterest = draft.Statement.Result.CreditInterest,
        DebitInterest = draft.Statement.Result.DebitInterest,
        NetInterest = draft.Statement.Result.NetInterest,
        Intervals = [.. draft.Statement.Result.Intervals.Select(mapper.Map<ScalarIntervalDto>)],
        WithholdingTax = new WithholdingDto { RatePercent = draft.Withholding.Rate, Amount = draft.Withholding.Amount, BasisCode = draft.Withholding.Code },
        SafeHarbourStatus = draft.Status,
        SafeHarbour = draft.Verdicts.ToDictionary(v => v.Key, v => mapper.Map<SafeHarbourVerdictDto>(v.Value), StringComparer.Ordinal),
    };

    private async Task<(Guid LiquidationId, Guid? JournalId)> PersistAsync(
        FxCashPool pool,
        LiquidationPeriod period,
        IReadOnlyList<LiquidationDraft> drafts,
        LiquidationTotals totals,
        CancellationToken cancellationToken)
    {
        var roles = new List<string> { FxAccountRoles.InterestExpenseIntercompany, FxAccountRoles.InterestIncomeIntercompany };
        foreach (var draft in drafts)
        {
            if (draft.Withholding.Amount > 0m)
            {
                roles.Add(draft.Statement.Result.NetInterest < 0m ? FxAccountRoles.WithholdingTaxReceivable : FxAccountRoles.WithholdingTaxPayable);
            }

            if (draft.Participant.IntercompanyCurrentAccountId is null)
            {
                throw FxHedgingErrors.IntercompanyAccountMissing(draft.Participant.Id.ToString());
            }
        }

        var accounts = await poster.AccountsForAsync(roles, cancellationToken).ConfigureAwait(false);
        var liquidation = new FxCashPoolLiquidation
        {
            PoolId = pool.Id,
            FiscalYear = period.Year,
            Quarter = period.Quarter,
            PeriodStart = period.Start,
            PeriodEnd = period.End,
            Status = FxLiquidationStatuses.Posted,
            TotalCreditInterest = FxFormat.Money(totals.Credit),
            TotalDebitInterest = FxFormat.Money(totals.Debit),
            SafeHarbourBreaches = totals.Breaches,
        };
        liquidation.EnsureIdentity();
        await liquidations.AddAsync(liquidation, cancellationToken).ConfigureAwait(false);
        var entryLines = new List<FxPostingLine>();
        var label = string.Create(CultureInfo.InvariantCulture, $"{pool.PoolCode} {period.Year}Q{period.Quarter}");
        var capitalisation = period.End.AddDays(1);
        foreach (var draft in drafts)
        {
            var result = draft.Statement.Result;
            var net = result.NetInterest;
            var tax = draft.Withholding.Amount;
            await lines.AddAsync(
                new FxCashPoolLiquidationLine
                {
                    LiquidationId = liquidation.Id,
                    ParticipantId = draft.Participant.Id,
                    CreditorNumbers = result.CreditorNumbers,
                    DebtorNumbers = result.DebtorNumbers,
                    CreditRate = draft.Statement.CreditRate,
                    DebitRate = draft.Statement.DebitRate,
                    CreditInterest = result.CreditInterest,
                    DebitInterest = result.DebitInterest,
                    NetInterest = net,
                    WithholdingTaxAmount = tax,
                    NoteType = draft.NoteType,
                    NoteNumber = draft.NoteNumber,
                    SafeHarbourStatus = draft.Status,
                    SafeHarbourDetail = JsonSerializer.Serialize(draft.Verdicts, JsonOptions),
                },
                cancellationToken).ConfigureAwait(false);
            if (net == 0m)
            {
                continue;
            }

            Book(entryLines, accounts, draft, label + " " + draft.NoteNumber);

            // The net interest is capitalised on the intercompany current account from the first day of the next quarter.
            var closing = await reader.IntercompanyBalanceAsync(draft.Participant.Id, capitalisation, cancellationToken).ConfigureAwait(false);
            var toAccount = FxFormat.Money(net < 0m ? net + tax : net - tax);
            await ledger.AddAsync(
                new FxCashPoolScalarEntry
                {
                    PoolId = pool.Id,
                    ParticipantId = draft.Participant.Id,
                    ValueDate = capitalisation,
                    MovementAmount = toAccount,
                    BalanceAfter = FxFormat.Money(closing + toAccount),
                    EntryType = "liquidation",
                },
                cancellationToken).ConfigureAwait(false);
        }

        Guid? journalId = null;
        if (entryLines.Count > 0)
        {
            journalId = await poster.PostLinesAsync(period.End, SourceType, liquidation.Id, "Cash pool interest " + label, entryLines, cancellationToken).ConfigureAwait(false);
        }

        liquidation.JournalEntryId = journalId;
        liquidation.PostedAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (liquidation.Id, journalId);
    }
}
