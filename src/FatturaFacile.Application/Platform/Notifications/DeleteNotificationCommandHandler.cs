// <copyright file="DeleteNotificationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="DeleteNotificationCommand"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="inbox">The inbox.</param>
/// <param name="notifications">The entries.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteNotificationCommandHandler(NotificationUser user, UserNotificationInbox inbox, IRepository<UserNotification> notifications, IUnitOfWork unitOfWork) : IRequestHandler<DeleteNotificationCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteNotificationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteNotificationCommand request, CancellationToken cancellationToken)
    {
        var userId = user.RequireId();
        notifications.Remove(await inbox.RequireAsync(userId, request.Id, cancellationToken).ConfigureAwait(false));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await inbox.PublishAsync(userId, latest: null, cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
