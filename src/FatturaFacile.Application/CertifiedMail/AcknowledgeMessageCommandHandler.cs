// <copyright file="AcknowledgeMessageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="AcknowledgeMessageCommand"/>.
/// </summary>
/// <param name="messages">The messages.</param>
/// <param name="deadlines">The deadlines.</param>
/// <param name="views">The views.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AcknowledgeMessageCommandHandler(
    IRepository<CertifiedMessage> messages,
    IRepository<LegalDeadline> deadlines,
    CertifiedMailViews views,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AcknowledgeMessageCommand, MessageDetailDto>
{
    /// <inheritdoc/>
    public Task<MessageDetailDto> Handle(AcknowledgeMessageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MessageDetailDto> HandleCoreAsync(AcknowledgeMessageCommand request, CancellationToken cancellationToken)
    {
        var message = await messages.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.MessageNotFound();
        if (message.AcknowledgedAt is null)
        {
            var now = clock.UtcNow;
            message.AcknowledgedAt = now;
            message.AcknowledgedBy = currentUser.UserId;
            message.TakenChargeAt = now;
            message.AssignedUserId ??= currentUser.UserId;
            if (CertifiedMailVocabulary.OpenTriage.Contains(message.TriageStatus, StringComparer.Ordinal))
            {
                message.TriageStatus = CertifiedMailVocabulary.InProgress;
            }

            var open = await deadlines.ListAsync(
                d => d.MessageId == message.Id && d.Status == CertifiedMailVocabulary.DeadlineOpen && d.AcknowledgedAt == null,
                cancellationToken).ConfigureAwait(false);
            foreach (var deadline in open)
            {
                deadline.AcknowledgedAt = now;
                deadline.AcknowledgedBy = currentUser.UserId;
                deadlines.Update(deadline);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await views.DetailAsync(message.Id, cancellationToken).ConfigureAwait(false);
    }
}
