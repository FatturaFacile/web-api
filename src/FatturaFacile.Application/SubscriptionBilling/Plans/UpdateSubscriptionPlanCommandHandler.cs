// <copyright file="UpdateSubscriptionPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Plans;

/// <summary>
/// Handles <see cref="UpdateSubscriptionPlanCommand"/> (Laravel "PlanController::update").
/// </summary>
/// <param name="plans">The plans.</param>
/// <param name="reader">The plan presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateSubscriptionPlanCommandHandler(IRepository<SubscriptionPlan> plans, PlanReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateSubscriptionPlanCommand, PlanDto>
{
    /// <inheritdoc/>
    public Task<PlanDto> Handle(UpdateSubscriptionPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PlanDto> HandleCoreAsync(UpdateSubscriptionPlanCommand command, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(command.PlanId, cancellationToken).ConfigureAwait(false)
            ?? throw SubscriptionBillingErrors.PlanNotFound();
        if (command.Name.HasValue)
        {
            plan.Rename(command.Name.Value!);
        }

        if (command.Description.HasValue)
        {
            plan.Describe(command.Description.Value);
        }

        if (command.IsActive.Value is { } active)
        {
            plan.SetActive(active);
        }

        if (command.TaxRate.HasValue)
        {
            plan.SetTaxRate(command.TaxRate.Value);
        }

        if (command.TrialPeriodDays.Value is { } trialDays)
        {
            plan.SetTrialPeriodDays(trialDays);
        }

        if (command.RenewalPriceIncreasePercent.Value is { } increase)
        {
            plan.SetRenewalPriceIncrease(increase);
        }

        if (command.RevenueAccountId.HasValue)
        {
            plan.SetRevenueAccount(command.RevenueAccountId.Value);
        }

        if (command.DeferredRevenueAccountId.HasValue)
        {
            plan.SetDeferredRevenueAccount(command.DeferredRevenueAccountId.Value);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([plan], cancellationToken).ConfigureAwait(false))[0];
    }
}
