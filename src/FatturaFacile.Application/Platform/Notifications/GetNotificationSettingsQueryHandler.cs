// <copyright file="GetNotificationSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="GetNotificationSettingsQuery"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="store">The settings.</param>
public sealed class GetNotificationSettingsQueryHandler(NotificationUser user, NotificationSettingStore store) : IRequestHandler<GetNotificationSettingsQuery, NotificationSettingsDto>
{
    /// <inheritdoc/>
    public Task<NotificationSettingsDto> Handle(GetNotificationSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<NotificationSettingsDto> HandleCoreAsync(CancellationToken cancellationToken) =>
        NotificationSettingsDto.From(await store.GetAsync(user.RequireId(), create: false, cancellationToken).ConfigureAwait(false));
}
