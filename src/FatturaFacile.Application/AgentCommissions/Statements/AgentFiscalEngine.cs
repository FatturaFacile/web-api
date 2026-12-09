// <copyright file="AgentFiscalEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.FiscalParameters;
using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// The Italian agent fiscal engine (Laravel "FiscalEngine"): Enasarco contribution (company and agent share) with the yearly ceiling
/// (massimale) and floor (minimale), FIRR accrual, withholding tax and VAT on a settlement. Every figure comes from
/// <see cref="FiscalParameterResolver"/>; the engine only applies it.
/// Contributions are computed on the cumulative base of the year and the delta against what was already applied is returned, so
/// rounding never drifts and the invoice that crosses the massimale is split exactly at the boundary: only the part below the
/// ceiling is contributed, the rest is zero.
/// </summary>
/// <param name="parameters">The fiscal parameters.</param>
public sealed class AgentFiscalEngine(FiscalParameterResolver parameters)
{
    private const decimal Hundred = 100m;

    /// <summary>Gets the FIRR over a cumulative yearly commission, progressive by bracket.</summary>
    /// <param name="cumulative">The cumulative commission of the year.</param>
    /// <param name="brackets">The brackets, in ascending order.</param>
    /// <returns>The FIRR, rounded to cents.</returns>
    public static decimal FirrOn(decimal cumulative, IReadOnlyList<FirrBracket> brackets)
    {
        ArgumentNullException.ThrowIfNull(brackets);
        var total = 0m;
        var previous = 0m;
        foreach (var bracket in brackets)
        {
            if (cumulative <= previous)
            {
                break;
            }

            var top = bracket.UpTo is { } ceiling ? Math.Min(cumulative, ceiling) : cumulative;
            total += (top - previous) * bracket.Rate / Hundred;
            previous = top;
        }

        return CommissionMath.Round(total);
    }

    /// <summary>
    /// Works out what a settlement of a gross commission changes: the contributions, FIRR, withholding and VAT of the delta, and the
    /// new cumulative figures of the year.
    /// </summary>
    /// <param name="profile">The agent.</param>
    /// <param name="year">The year of the end of the period.</param>
    /// <param name="gross">The sum of the statement lines, negative for a net clawback.</param>
    /// <param name="balance">The cumulative figures of the year before the settlement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">A parameter that the agent needs is not configured.</exception>
    public Task<FiscalFigures> SettleAsync(AgentProfile profile, int year, decimal gross, AgentYearBalance balance, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(balance);
        return SettleCoreAsync(profile, year, gross, balance, cancellationToken);
    }

    private async Task<FiscalFigures> SettleCoreAsync(AgentProfile profile, int year, decimal gross, AgentYearBalance balance, CancellationToken cancellationToken)
    {
        var italian = AgentFiscalRules.IsItalianRegime(profile);
        var mandate = AgentFiscalRules.MandateOf(profile);
        var commissionAfter = CommissionMath.Round(balance.CommissionYtd + gross);
        var plain = new FiscalFigures
        {
            Mandate = mandate,
            AppliesEnasarco = italian,
            CommissionYtdAfter = commissionAfter,
            EnasarcoBaseYtdAfter = balance.EnasarcoBaseYtd,
            EnasarcoAgentYtdAfter = balance.EnasarcoAgentYtd,
            EnasarcoCompanyYtdAfter = balance.EnasarcoCompanyYtd,
            FirrYtdAfter = balance.FirrYtd,
        };
        if (!italian)
        {
            return plain;
        }

        var massimale = await parameters.RequireValueAsync(FiscalParameterCodes.EnasarcoMassimale, mandate, year, cancellationToken).ConfigureAwait(false);
        var minimale = await parameters.RequireValueAsync(FiscalParameterCodes.EnasarcoMinimale, mandate, year, cancellationToken).ConfigureAwait(false);
        var agentRate = await parameters.RequireValueAsync(FiscalParameterCodes.EnasarcoAgentRate, mandate, year, cancellationToken).ConfigureAwait(false);
        var companyRate = await parameters.RequireValueAsync(FiscalParameterCodes.EnasarcoCompanyRate, mandate, year, cancellationToken).ConfigureAwait(false);

        var before = balance.EnasarcoBaseYtd;
        var delta = gross < 0m
            ? -Math.Min(-gross, before)
            : Math.Max(0m, Math.Min(gross, Math.Max(0m, massimale - before)));
        var after = before + delta;
        var agentAfter = CommissionMath.Round(after * agentRate / Hundred);
        var companyAfter = CommissionMath.Round(after * companyRate / Hundred);
        var agentDelta = agentAfter - balance.EnasarcoAgentYtd;
        var companyDelta = companyAfter - balance.EnasarcoCompanyYtd;
        var totalContribution = agentAfter + companyAfter;
        var enasarcoAgent = CommissionMath.Round(agentDelta);

        var firr = 0m;
        var firrAfter = balance.FirrYtd;
        if (profile.FirrEnabled)
        {
            var brackets = await parameters.BracketsAsync(FiscalParameterCodes.FirrBrackets, mandate, year, cancellationToken).ConfigureAwait(false);
            var firrDelta = FirrOn(Math.Max(0m, commissionAfter), brackets) - FirrOn(Math.Max(0m, balance.CommissionYtd), brackets);
            firr = CommissionMath.Round(firrDelta);
            firrAfter = CommissionMath.Round(balance.FirrYtd + firrDelta);
        }

        var basePercent = await parameters
            .RequireValueAsync(
                profile.HasOwnOrganization ? FiscalParameterCodes.WithholdingBaseWithOrganization : FiscalParameterCodes.WithholdingBaseWithoutOrganization,
                mandate: null,
                year,
                cancellationToken)
            .ConfigureAwait(false);
        var withholdingBase = CommissionMath.Round((gross - enasarcoAgent) * basePercent / Hundred);
        var withholdingRate = await parameters.RequireValueAsync(FiscalParameterCodes.WithholdingRate, mandate: null, year, cancellationToken).ConfigureAwait(false);
        decimal? vatRate = null;
        var vat = 0m;
        if (profile.VatApplies)
        {
            var rate = await parameters.RequireValueAsync(FiscalParameterCodes.VatRate, mandate: null, year, cancellationToken).ConfigureAwait(false);
            vatRate = CommissionMath.Round(rate, CommissionMath.RateScale);
            vat = CommissionMath.Round(gross * rate / Hundred);
        }

        return plain with
        {
            EnasarcoBase = CommissionMath.Round(delta),
            EnasarcoAgent = enasarcoAgent,
            EnasarcoCompany = CommissionMath.Round(companyDelta),
            Firr = firr,
            WithholdingBase = withholdingBase,
            Withholding = CommissionMath.Round(withholdingBase * withholdingRate / Hundred),
            Vat = vat,
            Massimale = CommissionMath.Round(massimale),
            Minimale = CommissionMath.Round(minimale),
            MassimaleReached = after >= massimale,
            MinimaleReached = totalContribution >= minimale,
            MinimaleShortfall = CommissionMath.Round(Math.Max(0m, minimale - totalContribution)),
            EnasarcoBaseYtdAfter = CommissionMath.Round(after),
            EnasarcoAgentYtdAfter = agentAfter,
            EnasarcoCompanyYtdAfter = companyAfter,
            FirrYtdAfter = firrAfter,
            EnasarcoAgentRate = CommissionMath.Round(agentRate, CommissionMath.RateScale),
            EnasarcoCompanyRate = CommissionMath.Round(companyRate, CommissionMath.RateScale),
            WithholdingRate = CommissionMath.Round(withholdingRate, CommissionMath.RateScale),
            VatRate = vatRate,
        };
    }
}
