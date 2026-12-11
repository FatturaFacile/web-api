// <copyright file="GetSubscriptionPlanQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Plans;

/// <summary>
/// Handles <see cref="GetSubscriptionPlanQuery"/>.
/// </summary>
/// <param name="plans">The plans.</param>
/// <param name="reader">The plan presenter.</param>
public sealed class GetSubscriptionPlanQueryHandler(IRepository<SubscriptionPlan> plans, PlanReader reader) : IRequestHandler<GetSubscriptionPlanQuery, PlanDto>
{
    /// <inheritdoc/>
    public Task<PlanDto> Handle(GetSubscriptionPlanQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PlanDto> HandleCoreAsync(GetSubscriptionPlanQuery request, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(request.PlanId, cancellationToken).ConfigureAwait(false)
            ?? throw SubscriptionBillingErrors.PlanNotFound();
        return (await reader.PresentAsync([plan], cancellationToken).ConfigureAwait(false))[0];
    }
}
