// <copyright file="DowngradeSubscriptionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Handles <see cref="DowngradeSubscriptionCommand"/> (Laravel "SubscriptionLifecycleService::downgradeSubscription").
/// </summary>
/// <param name="loader">The subscription loader.</param>
/// <param name="changer">The plan and quantity changes.</param>
/// <param name="reader">The subscription presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DowngradeSubscriptionCommandHandler(SubscriptionLoader loader, SubscriptionPlanChanger changer, SubscriptionReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<DowngradeSubscriptionCommand, SubscriptionDto>
{
    /// <inheritdoc/>
    public Task<SubscriptionDto> Handle(DowngradeSubscriptionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SubscriptionDto> HandleCoreAsync(DowngradeSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var context = await loader.LoadAsync(command.SubscriptionId, cancellationToken).ConfigureAwait(false);
        await changer.ChangePlanAsync(context, command.NewPlanId.Value!.Value, command.Quantity.Value, SubscriptionChangeTypes.Downgrade, command.EffectiveDate.Value, command.ChangeReason.Value, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([context.Subscription], detailed: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
