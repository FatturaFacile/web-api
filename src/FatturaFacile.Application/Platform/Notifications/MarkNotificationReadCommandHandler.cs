// <copyright file="MarkNotificationReadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Realtime;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="MarkNotificationReadCommand"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="inbox">The inbox.</param>
/// <param name="clock">The clock.</param>
/// <param name="tracker">The delivery register.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class MarkNotificationReadCommandHandler(NotificationUser user, UserNotificationInbox inbox, IDateTimeProvider clock, NotificationOpenTracker tracker, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<MarkNotificationReadCommand, NotificationPayload>
{
    /// <inheritdoc/>
    public Task<NotificationPayload> Handle(MarkNotificationReadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NotificationPayload> HandleCoreAsync(MarkNotificationReadCommand request, CancellationToken cancellationToken)
    {
        var userId = user.RequireId();
        var entry = await inbox.RequireAsync(userId, request.Id, cancellationToken).ConfigureAwait(false);
        entry.ReadAt ??= clock.UtcNow;
        await tracker.OpenAsync(userId, [entry.Id], cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await inbox.PublishAsync(userId, latest: null, cancellationToken).ConfigureAwait(false);
        return mapper.Map<NotificationPayload>(entry);
    }
}
