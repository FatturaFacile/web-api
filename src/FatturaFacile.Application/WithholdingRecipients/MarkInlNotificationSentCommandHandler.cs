// <copyright file="MarkInlNotificationSentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="MarkInlNotificationSentCommand"/>; a cancelled communication cannot be sent.</summary>
/// <param name="notifications">The communications.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MarkInlNotificationSentCommandHandler(
    IRepository<OccasionalInlNotification> notifications,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<MarkInlNotificationSentCommand, RecipientInlNotificationDto>
{
    /// <inheritdoc/>
    public Task<RecipientInlNotificationDto> Handle(MarkInlNotificationSentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecipientInlNotificationDto> HandleCoreAsync(MarkInlNotificationSentCommand request, CancellationToken cancellationToken)
    {
        var notification = await notifications.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw WithholdingRecipientErrors.InlNotificationNotFound();
        if (string.Equals(notification.Status, InlNotificationStatuses.Cancelled, StringComparison.Ordinal))
        {
            throw WithholdingRecipientErrors.InlCancelled();
        }

        notification.Status = InlNotificationStatuses.Sent;
        notification.SentAt = request.SentAt ?? clock.UtcNow;
        notification.ProtocolReference = request.ProtocolReference;
        notifications.Update(notification);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RecipientInlNotificationDto>(notification);
    }
}
