// <copyright file="LinkTelegramCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="LinkTelegramCommand"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="store">The settings.</param>
/// <param name="options">The bot.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LinkTelegramCommandHandler(NotificationUser user, NotificationSettingStore store, IOptions<TelegramBotOptions> options, IDateTimeProvider clock, IUnitOfWork unitOfWork) : IRequestHandler<LinkTelegramCommand, TelegramLinkDto>
{
    /// <inheritdoc/>
    public Task<TelegramLinkDto> Handle(LinkTelegramCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<TelegramLinkDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var userId = user.RequireId();
        var bot = options.Value.BotUsername;
        if (string.IsNullOrWhiteSpace(bot))
        {
            throw new ConflictException("telegram_not_configured", "The Telegram bot is not configured.");
        }

        var token = TelegramLinkTokens.Create();
        var setting = await store.GetAsync(userId, create: true, cancellationToken).ConfigureAwait(false);
        setting.TelegramLinkTokenHash = TelegramLinkTokens.Hash(token);
        setting.TelegramLinkTokenExpiresAt = clock.UtcNow.Add(TelegramLinkTokens.Lifetime);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new TelegramLinkDto($"https://t.me/{Uri.EscapeDataString(bot)}?start={token}");
    }
}
