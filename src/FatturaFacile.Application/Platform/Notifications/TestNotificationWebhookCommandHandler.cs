// <copyright file="TestNotificationWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="TestNotificationWebhookCommand"/>.</summary>
/// <param name="webhooks">The webhooks.</param>
/// <param name="sender">The sender.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TestNotificationWebhookCommandHandler(IRepository<NotificationWebhook> webhooks, NotificationWebhookSender sender, IUnitOfWork unitOfWork) : IRequestHandler<TestNotificationWebhookCommand, NotificationWebhookResultDto>
{
    /// <inheritdoc/>
    public Task<NotificationWebhookResultDto> Handle(TestNotificationWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NotificationWebhookResultDto> HandleCoreAsync(TestNotificationWebhookCommand request, CancellationToken cancellationToken)
    {
        var webhook = await webhooks.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("Webhook", request.Id.ToString());
        var data = new Dictionary<string, object?>(StringComparer.Ordinal) { ["message"] = "Test webhook event from FatturaFacile Notification Center" };
        var result = await sender.SendAsync(webhook, NotificationWebhookRules.TestEvent, data, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}
