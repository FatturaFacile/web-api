// <copyright file="RenewEffectCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>
/// Handles <see cref="RenewEffectCommand"/> (Laravel "EffectLifecycle::renew"): the original closes as renewed, the deferral interest
/// accrues, the payment on account is booked and a new effect takes over the covered installments.
/// </summary>
/// <param name="effects">The effects.</param>
/// <param name="calculator">The renewal figures.</param>
/// <param name="numbering">The protocol numbers.</param>
/// <param name="schedule">The covered installments.</param>
/// <param name="ledger">The ledger entries.</param>
/// <param name="trail">The audit trail.</param>
/// <param name="reader">The effect reader.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RenewEffectCommandHandler(
    IRepository<PortfolioEffect> effects,
    RenewalCalculator calculator,
    EffectNumbering numbering,
    RenewalSchedule schedule,
    PortfolioLedger ledger,
    EffectTrail trail,
    EffectReader reader,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RenewEffectCommand, RenewalResultDto>
{
    /// <inheritdoc/>
    public Task<RenewalResultDto> Handle(RenewEffectCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RenewalResultDto> HandleCoreAsync(RenewEffectCommand request, CancellationToken cancellationToken)
    {
        var effect = await effects.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.EffectNotFound();
        var from = effect.Status;
        if (!EffectStatuses.CanMove(from, EffectStatuses.Renewed, effect.EffectType))
        {
            throw BillsPortfolioErrors.IllegalTransition(from, EffectStatuses.Renewed);
        }

        var date = request.RenewedAt.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        var figures = await calculator.ComputeAsync(effect, request, cancellationToken).ConfigureAwait(false);
        var bank = request.BankAccountId.Value;
        if (figures.PartialPaymentAmount > 0m && bank is null)
        {
            throw BillsPortfolioErrors.BankAccountRequired();
        }

        var renewal = await CreateAsync(effect, request, figures, date, cancellationToken).ConfigureAwait(false);
        var entry = await ledger.PostAsync(
            new PortfolioEntry(
                effect,
                JournalTypes.PortfolioRenewalSource,
                "EFF-REN",
                date,
                "Effetto " + effect.ProtocolNumber + ": rinnovo con " + renewal.ProtocolNumber,
                bank,
                PortfolioPostingPlanner.Renewal(effect, renewal, figures.InterestAmount, figures.PartialPaymentAmount)),
            cancellationToken).ConfigureAwait(false);
        if (entry is { } journal)
        {
            renewal.LinkRegistrationEntry(journal);
        }

        await schedule.CarryOverAsync(effect, renewal, clock.UtcNow, cancellationToken).ConfigureAwait(false);
        await schedule.CloseCasesAsync(effect.Id, date, cancellationToken).ConfigureAwait(false);
        effect.Close(EffectStatuses.Renewed, date);
        effects.Update(effect);
        await trail.RecordAsync(
            new EffectStep(effect.Id, EffectLifecycleEvent.Renewed, EffectStatuses.Renewed, date)
            {
                FromStatus = from,
                Amount = effect.Amount,
                JournalEntryId = entry,
                Notes = request.Notes.Value,
                Financials = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["interest"] = figures.InterestAmount,
                    ["partial_payment"] = figures.PartialPaymentAmount,
                    ["charges"] = figures.ChargesAmount,
                    ["deferral_days"] = figures.DeferralDays,
                    ["rate"] = figures.InterestRatePercentage,
                    ["renewal_effect_id"] = renewal.Id,
                },
            },
            cancellationToken).ConfigureAwait(false);
        await trail.RecordAsync(
            new EffectStep(renewal.Id, EffectLifecycleEvent.Registered, EffectStatuses.InPortfolio, date)
            {
                Amount = renewal.Amount,
                JournalEntryId = entry,
                Financials = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["renewed_from_effect_id"] = effect.Id,
                    ["stamp_duty_status"] = figures.Stamp.Status,
                },
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RenewalResultDto(
            await reader.DetailAsync(effect.Id, cancellationToken).ConfigureAwait(false),
            await reader.DetailAsync(renewal.Id, cancellationToken).ConfigureAwait(false));
    }

    private async Task<PortfolioEffect> CreateAsync(PortfolioEffect original, RenewEffectCommand request, RenewalFiguresDto figures, DateOnly date, CancellationToken cancellationToken)
    {
        var number = request.NewEffectNumber.Value;
        if (number is null)
        {
            var id = original.Id;
            var previous = await effects.CountAsync(e => e.RenewedFromEffectId == id, cancellationToken).ConfigureAwait(false);
            var suffix = "/R" + (previous + 1).ToString(CultureInfo.InvariantCulture);
            number = original.EffectNumber[..Math.Min(original.EffectNumber.Length, PortfolioEffect.NumberMaxLength - suffix.Length)] + suffix;
        }

        var type = original.EffectType;
        if (await effects.AnyAsync(e => e.EffectType == type && e.EffectNumber == number, cancellationToken).ConfigureAwait(false))
        {
            throw BillsPortfolioErrors.DuplicateNumber(number);
        }

        var protocol = await numbering.NextAsync(date.Year, cancellationToken).ConfigureAwait(false);
        var renewal = new PortfolioEffect(protocol, type, number, date, figures.NewDueDate, figures.NewAmount, original.Currency);
        renewal.SetParty((original.CustomerId ?? original.SupplierId)!.Value);
        renewal.Describe(original.Details() with { Notes = null });
        renewal.SetStamp(figures.Stamp);
        renewal.Renews(original.Id, figures.InterestAmount);
        await effects.AddAsync(renewal, cancellationToken).ConfigureAwait(false);
        return renewal;
    }
}
