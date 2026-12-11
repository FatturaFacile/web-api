// <copyright file="GetSubscriptionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Handles <see cref="GetSubscriptionQuery"/>.
/// </summary>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="reader">The subscription presenter.</param>
public sealed class GetSubscriptionQueryHandler(IRepository<Subscription> subscriptions, SubscriptionReader reader)
    : IRequestHandler<GetSubscriptionQuery, SubscriptionDto>
{
    /// <inheritdoc/>
    public Task<SubscriptionDto> Handle(GetSubscriptionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SubscriptionDto> HandleCoreAsync(GetSubscriptionQuery request, CancellationToken cancellationToken)
    {
        var subscription = await subscriptions.GetByIdAsync(request.SubscriptionId, cancellationToken).ConfigureAwait(false)
            ?? throw SubscriptionBillingErrors.SubscriptionNotFound();
        return (await reader.PresentAsync([subscription], detailed: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
