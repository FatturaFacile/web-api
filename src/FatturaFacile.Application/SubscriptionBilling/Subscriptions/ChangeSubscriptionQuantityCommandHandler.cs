// <copyright file="ChangeSubscriptionQuantityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Handles <see cref="ChangeSubscriptionQuantityCommand"/> (Laravel "SubscriptionLifecycleService::changeQuantity").
/// </summary>
/// <param name="loader">The subscription loader.</param>
/// <param name="changer">The plan and quantity changes.</param>
/// <param name="reader">The subscription presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ChangeSubscriptionQuantityCommandHandler(SubscriptionLoader loader, SubscriptionPlanChanger changer, SubscriptionReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<ChangeSubscriptionQuantityCommand, SubscriptionDto>
{
    /// <inheritdoc/>
    public Task<SubscriptionDto> Handle(ChangeSubscriptionQuantityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SubscriptionDto> HandleCoreAsync(ChangeSubscriptionQuantityCommand command, CancellationToken cancellationToken)
    {
        var context = await loader.LoadAsync(command.SubscriptionId, cancellationToken).ConfigureAwait(false);
        await changer.ChangeQuantityAsync(context, command.Quantity.Value!.Value, command.EffectiveDate.Value, command.Reason.Value, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([context.Subscription], detailed: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
