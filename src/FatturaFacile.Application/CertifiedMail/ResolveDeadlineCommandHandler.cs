// <copyright file="ResolveDeadlineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="ResolveDeadlineCommand"/>.
/// </summary>
/// <param name="deadlines">The deadlines.</param>
/// <param name="messages">The messages.</param>
/// <param name="views">The views.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResolveDeadlineCommandHandler(
    IRepository<LegalDeadline> deadlines,
    IRepository<CertifiedMessage> messages,
    CertifiedMailViews views,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ResolveDeadlineCommand, DeadlineDto>
{
    /// <inheritdoc/>
    public Task<DeadlineDto> Handle(ResolveDeadlineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DeadlineDto> HandleCoreAsync(ResolveDeadlineCommand request, CancellationToken cancellationToken)
    {
        var deadline = await deadlines.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.DeadlineNotFound();
        if (string.Equals(deadline.Status, CertifiedMailVocabulary.DeadlineOpen, StringComparison.Ordinal))
        {
            deadline.Status = CertifiedMailVocabulary.DeadlineResolved;
            deadline.ResolvedBy = currentUser.UserId;
            deadline.ResolvedAt = clock.UtcNow;
            deadline.ResolutionNote = request.ResolutionNote;
            deadline.AcknowledgedBy ??= currentUser.UserId;
            deadline.AcknowledgedAt ??= clock.UtcNow;
            if (await messages.GetByIdAsync(deadline.MessageId, cancellationToken).ConfigureAwait(false) is { } message)
            {
                var others = await deadlines.ListAsync(
                    d => d.MessageId == message.Id && d.Id != deadline.Id && d.Status == CertifiedMailVocabulary.DeadlineOpen,
                    cancellationToken).ConfigureAwait(false);
                DeadlineService.Apply(message, others);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return views.ToView(deadline);
    }
}
