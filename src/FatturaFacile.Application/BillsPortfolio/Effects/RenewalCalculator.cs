// <copyright file="RenewalCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>The figures of a renewal (Laravel "EffectLifecycle::figures"), also used by the preview.</summary>
/// <param name="cases">The open protest cases.</param>
/// <param name="stamps">The stamp rules.</param>
/// <param name="clock">The clock.</param>
public sealed class RenewalCalculator(PortfolioCases cases, StampRuleResolver stamps, IDateTimeProvider clock)
{
    private const int SwissDayBasis = 365;
    private const int DayBasis = 360;

    /// <summary>Computes the figures.</summary>
    /// <param name="effect">The effect to renew.</param>
    /// <param name="terms">The terms.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    public Task<RenewalFiguresDto> ComputeAsync(PortfolioEffect effect, RenewEffectCommand terms, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(effect);
        ArgumentNullException.ThrowIfNull(terms);
        return ComputeCoreAsync(effect, terms, cancellationToken);
    }

    private async Task<RenewalFiguresDto> ComputeCoreAsync(PortfolioEffect effect, RenewEffectCommand terms, CancellationToken cancellationToken)
    {
        var payment = StampDutyCalculator.Round(terms.PartialPaymentAmount.Value ?? 0m);
        var charged = string.Equals(effect.Direction, EffectDirections.Receivable, StringComparison.Ordinal) && EffectStatuses.IsException(effect.Status);
        var charges = charged ? await cases.OpenChargesAsync(effect.Id, cancellationToken).ConfigureAwait(false) : 0m;
        var balance = effect.Amount + charges;
        if (payment > balance)
        {
            throw BillsPortfolioErrors.PaymentExceedsBalance(balance, payment);
        }

        var residual = balance - payment;
        var newDue = terms.NewDueDate.Value!.Value;
        var days = terms.DeferralDays.Value ?? Math.Max(0, newDue.DayNumber - effect.DueDate.DayNumber);
        var rate = terms.InterestRatePercentage.Value ?? 0m;
        var basis = string.Equals(effect.Currency, "CHF", StringComparison.Ordinal) ? SwissDayBasis : DayBasis;
        var interest = StampDutyCalculator.Round(residual * rate / 100m * days / basis);
        var renewed = residual + interest;
        if (renewed <= 0m)
        {
            throw BillsPortfolioErrors.RenewalNothingLeft();
        }

        var stamp = await stamps.AssessAsync(effect.EffectType, renewed, terms.StampDutyDeclared.Value, DateOnly.FromDateTime(clock.UtcNow), country: null, cancellationToken).ConfigureAwait(false);
        return new RenewalFiguresDto(effect.Amount, charges, balance, payment, residual, rate, days, interest, renewed, newDue, stamp);
    }
}
