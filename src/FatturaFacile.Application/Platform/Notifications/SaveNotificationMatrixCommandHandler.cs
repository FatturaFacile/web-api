// <copyright file="SaveNotificationMatrixCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="SaveNotificationMatrixCommand"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="matrix">The matrix.</param>
/// <param name="preferences">The preferences.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveNotificationMatrixCommandHandler(NotificationUser user, NotificationPreferenceMatrix matrix, IRepository<UserNotificationPreference> preferences, IUnitOfWork unitOfWork) : IRequestHandler<SaveNotificationMatrixCommand, NotificationPreferenceMatrixDto>
{
    /// <inheritdoc/>
    public Task<NotificationPreferenceMatrixDto> Handle(SaveNotificationMatrixCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NotificationPreferenceMatrixDto> HandleCoreAsync(SaveNotificationMatrixCommand request, CancellationToken cancellationToken)
    {
        var userId = user.RequireId();
        var stored = await preferences.ListAsync(p => p.UserId == userId, cancellationToken).ConfigureAwait(false);
        var byCell = stored.ToDictionary(p => (p.Channel, p.Category));
        var added = new HashSet<(string, string)>();
        foreach (var change in request.Preferences!)
        {
            var key = (change.Channel!, change.Category!);
            if (!byCell.TryGetValue(key, out var row))
            {
                row = new UserNotificationPreference { UserId = userId, Channel = key.Item1, Category = key.Item2 };
                byCell.Add(key, row);
                _ = added.Add(key);
                await preferences.AddAsync(row, cancellationToken).ConfigureAwait(false);
            }

            row.Enabled = change.Enabled ?? row.Enabled;
            row.Frequency = change.Frequency ?? row.Frequency;
            if (!added.Contains(key))
            {
                preferences.Update(row);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await matrix.BuildAsync(userId, cancellationToken).ConfigureAwait(false);
    }
}
