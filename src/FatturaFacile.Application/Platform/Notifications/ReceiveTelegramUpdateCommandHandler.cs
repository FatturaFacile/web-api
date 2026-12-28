// <copyright file="ReceiveTelegramUpdateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="ReceiveTelegramUpdateCommand"/>.</summary>
/// <param name="settings">The settings.</param>
/// <param name="options">The bot.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReceiveTelegramUpdateCommandHandler(IRepository<UserNotificationSetting> settings, IOptions<TelegramBotOptions> options, IDateTimeProvider clock, IUnitOfWork unitOfWork) : IRequestHandler<ReceiveTelegramUpdateCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(ReceiveTelegramUpdateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(ReceiveTelegramUpdateCommand request, CancellationToken cancellationToken)
    {
        var expected = options.Value.WebhookSecret;
        if (string.IsNullOrEmpty(expected) || !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(request.Secret)))
        {
            throw EntityNotFoundException.For("Webhook", "telegram");
        }

        const string Start = "/start ";
        var text = request.Text?.Trim() ?? string.Empty;
        if (request.ChatId is { Length: > 0 and <= 40 } chatId && text.StartsWith(Start, StringComparison.Ordinal))
        {
            var token = text[Start.Length..].Trim();
            if (token.Length == TelegramLinkTokens.Length)
            {
                var hash = TelegramLinkTokens.Hash(token);
                var now = clock.UtcNow;
                foreach (var setting in await settings.ListAsync(s => s.TelegramLinkTokenHash == hash && s.TelegramLinkTokenExpiresAt > now, cancellationToken).ConfigureAwait(false))
                {
                    setting.TelegramChatId = chatId;
                    setting.TelegramLinkTokenHash = null;
                    setting.TelegramLinkTokenExpiresAt = null;
                    settings.Update(setting);
                }

                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        return Unit.Value;
    }
}
