// <copyright file="PauseSubscriptionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Handles <see cref="PauseSubscriptionCommand"/> (Laravel "SubscriptionLifecycleService::pauseSubscription").
/// </summary>
/// <param name="loader">The subscription loader.</param>
/// <param name="lifecycle">The status changes of a subscription.</param>
/// <param name="reader">The subscription presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PauseSubscriptionCommandHandler(SubscriptionLoader loader, SubscriptionLifecycle lifecycle, SubscriptionReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<PauseSubscriptionCommand, SubscriptionDto>
{
    /// <summary>The reason of a pause that states none.</summary>
    public const string DefaultReason = "Paused";

    /// <inheritdoc/>
    public Task<SubscriptionDto> Handle(PauseSubscriptionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SubscriptionDto> HandleCoreAsync(PauseSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var context = await loader.LoadAsync(command.SubscriptionId, cancellationToken).ConfigureAwait(false);
        await lifecycle.PauseAsync(context, command.Reason.Value ?? DefaultReason, command.ResumeOn.Value, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([context.Subscription], detailed: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
