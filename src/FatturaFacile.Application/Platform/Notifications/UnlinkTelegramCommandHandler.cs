// <copyright file="UnlinkTelegramCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="UnlinkTelegramCommand"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="store">The settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UnlinkTelegramCommandHandler(NotificationUser user, NotificationSettingStore store, IUnitOfWork unitOfWork) : IRequestHandler<UnlinkTelegramCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(UnlinkTelegramCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var setting = await store.GetAsync(user.RequireId(), create: false, cancellationToken).ConfigureAwait(false);
        setting.TelegramChatId = null;
        setting.TelegramLinkTokenHash = null;
        setting.TelegramLinkTokenExpiresAt = null;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
