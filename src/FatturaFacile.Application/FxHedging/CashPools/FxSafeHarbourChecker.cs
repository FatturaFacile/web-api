// <copyright file="FxSafeHarbourChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.FxHedging.Accounting;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>
/// Validates the intercompany interest rates of a cash pool against the ESTV / AFC safe harbour (Laravel "SafeHarbourService"). The check is made from
/// the point of view of the Swiss company of the relationship: the participant when it is Swiss, otherwise the group holding when that is Swiss. A
/// participant with a positive intercompany balance lends to the pool (the lending rate applies), a negative one borrows (the borrowing rate applies).
/// Without a Swiss company the Italian strategy answers "not applicable". Every breach is written to the compliance audit trail.
/// </summary>
/// <param name="rates">The safe harbour rates.</param>
/// <param name="findings">The compliance findings.</param>
/// <param name="reader">The pool reader.</param>
/// <param name="strategies">The accounting strategies.</param>
public sealed class FxSafeHarbourChecker(
    IRepository<FxSafeHarbourRate> rates,
    IRepository<FxComplianceFinding> findings,
    CashPoolReader reader,
    FxAccountingStrategies strategies)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Validates the rate of one pool leg.</summary>
    /// <param name="pool">The pool.</param>
    /// <param name="participant">The participant.</param>
    /// <param name="intercompanyBalance">The intercompany balance that decides the leg.</param>
    /// <param name="yearFraction">The part of the year the interest runs for.</param>
    /// <param name="date">The day of the check.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verdict, or <see langword="null"/> when the participant has no intercompany balance (nothing is lent or borrowed).</returns>
    public Task<FxLegCheck?> CheckLegAsync(
        FxCashPool pool,
        FxCashPoolParticipant participant,
        decimal intercompanyBalance,
        decimal yearFraction,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pool);
        ArgumentNullException.ThrowIfNull(participant);
        return intercompanyBalance == 0m
            ? Task.FromResult<FxLegCheck?>(null)
            : CheckCoreAsync(pool, participant, intercompanyBalance, yearFraction, date, cancellationToken);
    }

    /// <summary>Writes a breach, or a missing rate, to the audit trail; any other verdict leaves no trace.</summary>
    /// <param name="subjectType">The type of the subject.</param>
    /// <param name="subjectId">The subject.</param>
    /// <param name="verdict">The verdict.</param>
    /// <param name="blocked">Whether the operation was blocked.</param>
    /// <param name="detail">The context of the check.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The finding, or <see langword="null"/> when none was written; the caller saves the unit of work.</returns>
    public Task<FxComplianceFinding?> RecordAsync(
        string subjectType,
        Guid subjectId,
        FxSafeHarbourVerdict verdict,
        bool blocked,
        IReadOnlyDictionary<string, object?> detail,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(verdict);
        ArgumentNullException.ThrowIfNull(detail);
        var recorded = string.Equals(verdict.Status, FxSafeHarbourStatuses.Breach, StringComparison.Ordinal)
            || string.Equals(verdict.Status, FxSafeHarbourStatuses.MissingRate, StringComparison.Ordinal);
        return recorded
            ? RecordCoreAsync(subjectType, subjectId, verdict, blocked, detail, cancellationToken)
            : Task.FromResult<FxComplianceFinding?>(null);
    }

    private async Task<FxLegCheck?> CheckCoreAsync(
        FxCashPool pool,
        FxCashPoolParticipant participant,
        decimal intercompanyBalance,
        decimal yearFraction,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        var lends = intercompanyBalance > 0m;
        var applied = FxRateRule.Parse(lends ? pool.LendingRateRule : pool.BorrowingRateRule).Effective();
        var holdingJurisdiction = await reader.CompanyJurisdictionAsync(pool.GroupHoldingCompanyId, cancellationToken).ConfigureAwait(false);
        var participantJurisdiction = participant.Jurisdiction.ToUpperInvariant();
        string swissParty;
        string direction;
        if (string.Equals(participantJurisdiction, FxHedgingDefaults.Switzerland, StringComparison.Ordinal))
        {
            swissParty = "participant";
            direction = lends ? FxSafeHarbourDirections.AdvanceToRelated : FxSafeHarbourDirections.LoanFromRelated;
        }
        else if (string.Equals(holdingJurisdiction, FxHedgingDefaults.Switzerland, StringComparison.Ordinal))
        {
            swissParty = "holding";
            direction = lends ? FxSafeHarbourDirections.LoanFromRelated : FxSafeHarbourDirections.AdvanceToRelated;
        }
        else
        {
            var fallback = FxAccountingStrategies.Supports(holdingJurisdiction) ? holdingJurisdiction : FxHedgingDefaults.Italy;
            var neutral = strategies.ForJurisdiction(fallback).ValidateIntercompanyRate(new FxRateCheck(
                applied,
                FxSafeHarbourDirections.LoanFromRelated,
                pool.Currency,
                date.Year,
                Math.Abs(intercompanyBalance),
                yearFraction,
                MinLendingRate: null,
                MaxBorrowingRate: null,
                CircularReference: null,
                RateKnown: false));
            return new FxLegCheck(neutral, Direction: null, SwissParty: "none");
        }

        var rate = await RateForAsync(date.Year, pool.Currency, direction, FxFinancingCategories.Operational, cancellationToken).ConfigureAwait(false);
        var verdict = strategies.ForJurisdiction(FxHedgingDefaults.Switzerland).ValidateIntercompanyRate(new FxRateCheck(
            applied,
            direction,
            pool.Currency,
            date.Year,
            Math.Abs(intercompanyBalance),
            yearFraction,
            rate?.MinLendingRate,
            rate?.MaxBorrowingRate,
            rate?.CircularReference,
            rate is not null));
        return new FxLegCheck(verdict, direction, swissParty);
    }

    private async Task<FxComplianceFinding?> RecordCoreAsync(
        string subjectType,
        Guid subjectId,
        FxSafeHarbourVerdict verdict,
        bool blocked,
        IReadOnlyDictionary<string, object?> detail,
        CancellationToken cancellationToken)
    {
        var merged = new Dictionary<string, object?>(detail, StringComparer.Ordinal)
        {
            ["status"] = verdict.Status,
            ["applied_rate"] = verdict.AppliedRate,
            ["reference_rate"] = verdict.ReferenceRate,
            ["delta"] = verdict.Delta,
            ["hidden_distribution_base"] = verdict.HiddenDistributionBase,
            ["withholding_tax_rate"] = verdict.WithholdingTaxRate,
            ["withholding_tax_amount"] = verdict.WithholdingTaxAmount,
            ["withholding_tax_grossed_up"] = verdict.WithholdingTaxGrossedUp,
            ["message_code"] = verdict.MessageCode,
            ["circular_reference"] = verdict.CircularReference,
        };
        var finding = new FxComplianceFinding
        {
            SubjectType = subjectType,
            SubjectId = subjectId,
            Rule = FxFindingRules.EstvSafeHarbour,
            Status = verdict.Status,
            AppliedRate = verdict.AppliedRate,
            ReferenceRate = verdict.ReferenceRate,
            Delta = verdict.Delta,
            HiddenDistributionBase = verdict.HiddenDistributionBase,
            WithholdingTaxAmount = verdict.WithholdingTaxAmount,
            Blocked = blocked,
            Detail = JsonSerializer.Serialize(merged, JsonOptions),
        };
        await findings.AddAsync(finding, cancellationToken).ConfigureAwait(false);
        return finding;
    }

    private async Task<FxSafeHarbourRate?> RateForAsync(int year, string currency, string direction, string category, CancellationToken cancellationToken)
    {
        var code = currency.ToUpperInvariant();
        var matches = await rates.ListAsync(r => r.FiscalYear == year && r.Currency == code && r.Direction == direction && r.Category == category, cancellationToken).ConfigureAwait(false);

        // The row of the company wins over the baseline row.
        return matches.OrderBy(r => r.TenantId is null ? 1 : 0).FirstOrDefault();
    }
}
