// <copyright file="NotificationPreferenceMatrix.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Builds the matrix from the stored choices.</summary>
/// <param name="preferences">The preferences.</param>
public sealed class NotificationPreferenceMatrix(IRepository<UserNotificationPreference> preferences)
{
    /// <summary>Builds the matrix of a user.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matrix.</returns>
    public async Task<NotificationPreferenceMatrixDto> BuildAsync(Guid userId, CancellationToken cancellationToken)
    {
        var stored = await preferences.ListAsync(p => p.UserId == userId, cancellationToken).ConfigureAwait(false);
        var byCell = stored.ToDictionary(p => (p.Channel, p.Category));
        var cells = NotificationCatalog.Channels
            .SelectMany(channel => NotificationCatalog.Categories.Select(category => byCell.TryGetValue((channel, category), out var row)
                ? new NotificationPreferenceItemDto(channel, category, row.Enabled, row.Frequency, IsMandatory: false)
                : new NotificationPreferenceItemDto(channel, category, Enabled: true, NotificationCatalog.Immediate, IsMandatory: false)))
            .ToList();
        return new NotificationPreferenceMatrixDto(NotificationCatalog.Channels, NotificationCatalog.Categories, NotificationCatalog.Frequencies, [], cells);
    }
}
