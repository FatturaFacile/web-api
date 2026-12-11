// <copyright file="CreateSubscriptionPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Plans;

/// <summary>
/// Handles <see cref="CreateSubscriptionPlanCommand"/> (Laravel "PlanController::store"): saves the plan, its tiers in ladder order and
/// its features in one transaction.
/// </summary>
/// <param name="plans">The plans.</param>
/// <param name="tiers">The price tiers.</param>
/// <param name="features">The features.</param>
/// <param name="reader">The plan presenter.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateSubscriptionPlanCommandHandler(
    IRepository<SubscriptionPlan> plans,
    IRepository<PricingTier> tiers,
    IRepository<PlanFeature> features,
    PlanReader reader,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateSubscriptionPlanCommand, PlanDto>
{
    /// <inheritdoc/>
    public Task<PlanDto> Handle(CreateSubscriptionPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PlanDto> HandleCoreAsync(CreateSubscriptionPlanCommand command, CancellationToken cancellationToken)
    {
        var plan = new SubscriptionPlan(command.PlanCode.Value!, command.Name.Value!, new SubscriptionPlanTerms
        {
            Description = command.Description.Value,
            BillingInterval = command.BillingInterval.Value!,
            IntervalCount = command.IntervalCount.Value ?? 1,
            BillingAlignment = command.BillingAlignment.Value ?? BillingAlignments.Anniversary,
            PricingModel = command.PricingModel.Value ?? PricingModels.FlatFee,
            Currency = command.Currency.Value ?? "EUR",
            SetupFee = command.SetupFee.Value ?? 0m,
            BasePrice = command.BasePrice.Value!.Value,
            TaxRate = command.TaxRate.Value,
            TrialPeriodDays = command.TrialPeriodDays.Value ?? 0,
            MinCommitmentCycles = command.MinCommitmentCycles.Value ?? 1,
            RenewalPriceIncreasePercent = command.RenewalPriceIncreasePercent.Value ?? 0m,
            RevenueAccountId = command.RevenueAccountId.Value,
            DeferredRevenueAccountId = command.DeferredRevenueAccountId.Value,
            Translations = command.Translations.Value,
            Metadata = command.Metadata.Value,
        });
        plan.AssignTenant(tenants.TenantId);
        await plans.AddAsync(plan, cancellationToken).ConfigureAwait(false);

        var ladder = (command.Tiers.Value ?? []).OrderBy(t => t.FromQuantity.Value!.Value).ToList();
        for (var index = 0; index < ladder.Count; index++)
        {
            var input = ladder[index];
            var tier = new PricingTier(plan.Id, index + 1, input.FromQuantity.Value!.Value, input.ToQuantity.Value, input.UnitPrice.Value!.Value, input.FlatFee.Value ?? 0m);
            tier.AssignTenant(tenants.TenantId);
            await tiers.AddAsync(tier, cancellationToken).ConfigureAwait(false);
        }

        foreach (var input in command.Features.Value ?? [])
        {
            var feature = new PlanFeature(
                plan.Id,
                input.FeatureCode.Value!,
                input.Name.Value!,
                input.MetricType.Value ?? PlanFeatureMetricTypes.MeteredQuota,
                input.IncludedQuantity.Value ?? 0m,
                input.OverageUnitPrice.Value ?? 0m);
            feature.AssignTenant(tenants.TenantId);
            await features.AddAsync(feature, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([plan], cancellationToken).ConfigureAwait(false))[0];
    }
}
