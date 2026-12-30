// <copyright file="MarkAllNotificationsReadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="MarkAllNotificationsReadCommand"/>.</summary>
/// <param name="marker">The marker.</param>
public sealed class MarkAllNotificationsReadCommandHandler(NotificationMarker marker) : IRequestHandler<MarkAllNotificationsReadCommand, MarkedNotificationsDto>
{
    /// <inheritdoc/>
    public Task<MarkedNotificationsDto> Handle(MarkAllNotificationsReadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return marker.MarkReadAsync(ids: null, cancellationToken);
    }
}
