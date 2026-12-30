// <copyright file="RemoveFormDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>Handles <see cref="RemoveFormDocumentCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="documents">The documents.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveFormDocumentCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationEnrolmentFormDocument> documents,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveFormDocumentCommand>
{
    /// <inheritdoc/>
    public Task Handle(RemoveFormDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(RemoveFormDocumentCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var document = await documents.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Document not found.");
        documents.Remove(document);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
