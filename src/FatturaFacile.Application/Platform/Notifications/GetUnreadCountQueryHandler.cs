// <copyright file="GetUnreadCountQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="GetUnreadCountQuery"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="inbox">The inbox.</param>
public sealed class GetUnreadCountQueryHandler(NotificationUser user, UserNotificationInbox inbox) : IRequestHandler<GetUnreadCountQuery, UnreadCountDto>
{
    /// <inheritdoc/>
    public Task<UnreadCountDto> Handle(GetUnreadCountQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<UnreadCountDto> HandleCoreAsync(CancellationToken cancellationToken) =>
        new(await inbox.UnreadCountAsync(user.RequireId(), cancellationToken).ConfigureAwait(false));
}
