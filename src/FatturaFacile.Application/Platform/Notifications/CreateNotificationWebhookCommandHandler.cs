// <copyright file="CreateNotificationWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Integrations.Webhooks;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="CreateNotificationWebhookCommand"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="webhooks">The webhooks.</param>
/// <param name="transport">The transport.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateNotificationWebhookCommandHandler(
    NotificationUser user,
    IRepository<NotificationWebhook> webhooks,
    IWebhookTransport transport,
    ISecretProtector protector,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateNotificationWebhookCommand, NotificationWebhookDto>
{
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    private const int SecretLength = 40;

    /// <inheritdoc/>
    public Task<NotificationWebhookDto> Handle(CreateNotificationWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NotificationWebhookDto> HandleCoreAsync(CreateNotificationWebhookCommand request, CancellationToken cancellationToken)
    {
        var userId = user.RequireId();
        await NotificationWebhookRules.EnsureSafeAsync(transport, request.Url!, cancellationToken).ConfigureAwait(false);
        if (await webhooks.CountAsync(w => w.UserId == userId, cancellationToken).ConfigureAwait(false) >= NotificationWebhookRules.MaxPerUser)
        {
            throw new ConflictException("webhook_limit", "The maximum number of webhooks has been reached.");
        }

        var secret = request.Secret ?? RandomNumberGenerator.GetString(Alphabet, SecretLength);
        var webhook = new NotificationWebhook
        {
            UserId = userId,
            Name = request.Name!,
            Url = request.Url!,
            ProtectedSecret = protector.Protect(secret),
            EventKeysJson = NotificationWebhookRules.Serialize(request.EventKeys),
            TimeoutSeconds = request.TimeoutSeconds ?? 10,
            IsActive = request.IsActive ?? true,
        };
        await webhooks.AddAsync(webhook, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return NotificationWebhookRules.Present(webhook) with { Secret = secret };
    }
}
