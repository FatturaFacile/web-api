// <copyright file="SuspendSubscriptionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Handles <see cref="SuspendSubscriptionCommand"/> (Laravel "SubscriptionLifecycleService::suspendSubscription").
/// </summary>
/// <param name="loader">The subscription loader.</param>
/// <param name="lifecycle">The status changes of a subscription.</param>
/// <param name="reader">The subscription presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SuspendSubscriptionCommandHandler(SubscriptionLoader loader, SubscriptionLifecycle lifecycle, SubscriptionReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<SuspendSubscriptionCommand, SubscriptionDto>
{
    /// <summary>The reason of a suspension that states none.</summary>
    public const string DefaultReason = "Administrative suspension";

    /// <inheritdoc/>
    public Task<SubscriptionDto> Handle(SuspendSubscriptionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SubscriptionDto> HandleCoreAsync(SuspendSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var context = await loader.LoadAsync(command.SubscriptionId, cancellationToken).ConfigureAwait(false);
        await lifecycle.PauseAsync(context, command.Reason.Value ?? DefaultReason, resumeOn: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([context.Subscription], detailed: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
