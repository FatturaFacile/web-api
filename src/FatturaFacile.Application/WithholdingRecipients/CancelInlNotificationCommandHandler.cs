// <copyright file="CancelInlNotificationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="CancelInlNotificationCommand"/>.</summary>
/// <param name="notifications">The communications.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelInlNotificationCommandHandler(IRepository<OccasionalInlNotification> notifications, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelInlNotificationCommand, RecipientInlNotificationDto>
{
    /// <inheritdoc/>
    public Task<RecipientInlNotificationDto> Handle(CancelInlNotificationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecipientInlNotificationDto> HandleCoreAsync(CancelInlNotificationCommand request, CancellationToken cancellationToken)
    {
        var notification = await notifications.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw WithholdingRecipientErrors.InlNotificationNotFound();
        notification.Status = InlNotificationStatuses.Cancelled;
        notifications.Update(notification);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RecipientInlNotificationDto>(notification);
    }
}
