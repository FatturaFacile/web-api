// <copyright file="GetNotificationMatrixQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="GetNotificationMatrixQuery"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="matrix">The matrix.</param>
public sealed class GetNotificationMatrixQueryHandler(NotificationUser user, NotificationPreferenceMatrix matrix) : IRequestHandler<GetNotificationMatrixQuery, NotificationPreferenceMatrixDto>
{
    /// <inheritdoc/>
    public Task<NotificationPreferenceMatrixDto> Handle(GetNotificationMatrixQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return matrix.BuildAsync(user.RequireId(), cancellationToken);
    }
}
