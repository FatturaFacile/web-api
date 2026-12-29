// <copyright file="DeleteMemberDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Handles <see cref="DeleteMemberDocumentCommand"/>.</summary>
/// <remarks>The record is removed; the file stays in the store.</remarks>
/// <param name="gate">The capabilities.</param>
/// <param name="documents">The documents.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteMemberDocumentCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMemberDocument> documents,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteMemberDocumentCommand>
{
    /// <inheritdoc/>
    public Task Handle(DeleteMemberDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(DeleteMemberDocumentCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var document = await documents.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Document not found.");
        documents.Remove(document);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
