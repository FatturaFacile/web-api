// <copyright file="DeleteNotificationWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="DeleteNotificationWebhookCommand"/>.</summary>
/// <param name="webhooks">The webhooks.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteNotificationWebhookCommandHandler(IRepository<NotificationWebhook> webhooks, IUnitOfWork unitOfWork) : IRequestHandler<DeleteNotificationWebhookCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteNotificationWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteNotificationWebhookCommand request, CancellationToken cancellationToken)
    {
        var webhook = await webhooks.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("Webhook", request.Id.ToString());
        webhooks.Remove(webhook);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
