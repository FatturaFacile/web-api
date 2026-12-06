// <copyright file="TransitionSubscriptionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.BoundedContext;
using MediatR;

namespace FatturaFacile.Application.Sales.BoundedContext.Subscriptions;

/// <summary>
/// Handles <see cref="TransitionSubscriptionCommand"/> (Laravel "TransitionSubscriptionLifecycleHandler", transition branch): pause,
/// resume, activate, upgrade, downgrade (with a pro-rata adjustment), revalue by an ISTAT or LIK index, or cancel.
/// </summary>
/// <param name="subscriptions">The subscription repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class TransitionSubscriptionCommandHandler(IRepository<SbcRecurringSubscription> subscriptions, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<TransitionSubscriptionCommand, SbcRecurringSubscriptionDto>
{
    private const decimal DefaultIndexRate = 1.8m;
    private const int DefaultPlanChangeDays = 15;
    private const int DefaultPeriodDays = 30;
    private const string Active = CreateSubscriptionBuilder.Active;

    /// <inheritdoc/>
    public Task<SbcRecurringSubscriptionDto> Handle(TransitionSubscriptionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SbcRecurringSubscriptionDto> HandleCoreAsync(TransitionSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var subscription = await subscriptions.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SbcRecurringSubscription), command.Id);
        var action = command.Action.Value ?? SubscriptionLifecycleActions.RevalueIndex;
        var amount = subscription.RevaluedAmount;
        var status = subscription.LifecycleStatus;
        var proRata = subscription.ProRataAdjustmentAmount;
        var indexRate = subscription.LastIndexRatePct;
        string? churnReason = null;
        switch (action)
        {
            case SubscriptionLifecycleActions.Pause:
                status = "paused";
                break;
            case SubscriptionLifecycleActions.Resume:
            case SubscriptionLifecycleActions.Activate:
                status = Active;
                break;
            case SubscriptionLifecycleActions.Upgrade:
            case SubscriptionLifecycleActions.Downgrade:
                var newAmount = SbcMoney.Normalize(command.NewAmount.Value ?? amount);
                proRata = SbcMoney.AllocateProRata(
                    newAmount - amount,
                    command.ProRataActiveDays.Value ?? DefaultPlanChangeDays,
                    command.ProRataPeriodDays.Value ?? DefaultPeriodDays);
                amount = newAmount;
                status = string.Equals(action, SubscriptionLifecycleActions.Upgrade, StringComparison.Ordinal) ? "upgraded" : "downgraded";
                break;
            case SubscriptionLifecycleActions.RevalueIndex:
                indexRate = command.IndexRatePct.Value ?? DefaultIndexRate;
                amount = SbcMoney.Normalize(amount + SbcMoney.Percentage(amount, indexRate));
                break;
            default:
                status = "cancelled";
                churnReason = command.ChurnReason.Value ?? "Customer requested cancellation";
                break;
        }

        var mrr = string.Equals(status, "cancelled", StringComparison.Ordinal) || string.Equals(status, "paused", StringComparison.Ordinal) ? 0m : CreateSubscriptionBuilder.MonthlyRevenue(amount, subscription.BillingCycle);
        subscription.ApplyTransition(
            SbcMoney.ToCents(amount),
            SbcMoney.ToCents(proRata),
            SbcMoney.Round(indexRate, 3),
            SbcMoney.ToCents(mrr),
            status,
            churnReason);
        subscriptions.Update(subscription);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SbcRecurringSubscriptionDto>(subscription);
    }
}
