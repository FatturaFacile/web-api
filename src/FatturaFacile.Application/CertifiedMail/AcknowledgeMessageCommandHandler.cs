// <copyright file="AcknowledgeMessageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="AcknowledgeMessageCommand"/>.
/// </summary>
/// <param name="messages">The messages.</param>
/// <param name="acknowledger">The taking in charge.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AcknowledgeMessageCommandHandler(
    IRepository<CertifiedMessage> messages,
    MessageAcknowledger acknowledger,
    CertifiedMailViews views,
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
        if (await acknowledger.AcknowledgeAsync(message, cancellationToken).ConfigureAwait(false))
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await views.DetailAsync(message.Id, cancellationToken).ConfigureAwait(false);
    }
}
