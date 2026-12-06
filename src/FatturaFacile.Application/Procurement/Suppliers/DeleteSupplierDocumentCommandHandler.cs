// <copyright file="DeleteSupplierDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Handles <see cref="DeleteSupplierDocumentCommand"/> (Laravel "SupplierQualificationController::destroyDocument").
/// </summary>
/// <param name="documents">The supplier documents.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSupplierDocumentCommandHandler(IRepository<SupplierDocument> documents, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteSupplierDocumentCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteSupplierDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteSupplierDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = await documents.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ProcurementErrors.SupplierDocumentMissing();
        documents.Remove(document);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
