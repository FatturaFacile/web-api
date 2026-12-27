// <copyright file="MarkNotificationsReadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="MarkNotificationsReadCommand"/>.</summary>
/// <param name="marker">The marker.</param>
public sealed class MarkNotificationsReadCommandHandler(NotificationMarker marker) : IRequestHandler<MarkNotificationsReadCommand, MarkedNotificationsDto>
{
    /// <inheritdoc/>
    public Task<MarkedNotificationsDto> Handle(MarkNotificationsReadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return marker.MarkReadAsync(request.Ids, cancellationToken);
    }
}
