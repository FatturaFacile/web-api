// <copyright file="TriageMessageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Handles <see cref="TriageMessageCommand"/>.</summary>
/// <param name="messages">The messages.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TriageMessageCommandHandler(
    IRepository<CertifiedMessage> messages,
    CertifiedMailViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<TriageMessageCommand, MessageDetailDto>
{
    /// <inheritdoc/>
    public Task<MessageDetailDto> Handle(TriageMessageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MessageDetailDto> HandleCoreAsync(TriageMessageCommand request, CancellationToken cancellationToken)
    {
        var message = await messages.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.MessageNotFound();
        if (string.Equals(request.TriageStatus, CertifiedMailVocabulary.Unassigned, StringComparison.Ordinal) && message.AssignedUserId is not null)
        {
            throw CertifiedMailErrors.TriageInvalid();
        }

        message.TriageStatus = request.TriageStatus!;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.DetailAsync(message.Id, cancellationToken).ConfigureAwait(false);
    }
}
