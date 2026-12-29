// <copyright file="LinkEntityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Handles <see cref="LinkEntityCommand"/>.</summary>
/// <param name="messages">The messages.</param>
/// <param name="entities">The linkable records.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LinkEntityCommandHandler(
    IRepository<CertifiedMessage> messages,
    EntityDirectory entities,
    CertifiedMailViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<LinkEntityCommand, MessageDetailDto>
{
    /// <inheritdoc/>
    public Task<MessageDetailDto> Handle(LinkEntityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MessageDetailDto> HandleCoreAsync(LinkEntityCommand request, CancellationToken cancellationToken)
    {
        var message = await messages.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.MessageNotFound();
        var type = request.EntityType!;
        var target = request.EntityId.Value;
        if (target is { } id && !(await entities.LabelsAsync(type, [id], cancellationToken).ConfigureAwait(false)).ContainsKey(id))
        {
            throw CertifiedMailErrors.EntityNotFound();
        }

        switch (type)
        {
            case CertifiedMailVocabulary.Customer:
                message.CustomerId = target;
                break;
            case CertifiedMailVocabulary.Supplier:
                message.SupplierId = target;
                break;
            case CertifiedMailVocabulary.Employee:
                message.EmployeeId = target;
                break;
            case CertifiedMailVocabulary.LegalCase:
                message.LegalCaseId = target;
                break;
            default:
                message.ProjectId = target;
                break;
        }

        message.LinkMethod = "manual";
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.DetailAsync(message.Id, cancellationToken).ConfigureAwait(false);
    }
}
