// <copyright file="NotificationSettingStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Reads the settings row of a user, or its defaults.</summary>
/// <param name="settings">The settings.</param>
public sealed class NotificationSettingStore(IRepository<UserNotificationSetting> settings)
{
    /// <summary>Gets the tracked settings of a user, adding a row with the defaults when asked to.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="create">Whether a missing row is added to the unit of work.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    public async Task<UserNotificationSetting> GetAsync(Guid userId, bool create, CancellationToken cancellationToken)
    {
        var rows = await settings.ListAsync(s => s.UserId == userId, cancellationToken).ConfigureAwait(false);
        if (rows.Count > 0)
        {
            return await settings.GetByIdAsync(rows[0].Id, cancellationToken).ConfigureAwait(false) ?? rows[0];
        }

        var setting = new UserNotificationSetting { UserId = userId };
        if (create)
        {
            await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }

        return setting;
    }
}
