// <copyright file="DeleteInvoiceApprovalMatrixCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Takes a supplier invoice matrix out of force (Laravel "InvoiceApprovalController::destroyMatrix"): the row is kept, inactive.
/// </summary>
/// <param name="reader">The matrix reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteInvoiceApprovalMatrixCommandHandler(ApprovalMatrixReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteInvoiceApprovalMatrixCommand, bool>
{
    /// <inheritdoc />
    public Task<bool> Handle(DeleteInvoiceApprovalMatrixCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteInvoiceApprovalMatrixCommand request, CancellationToken cancellationToken)
    {
        var matrix = await reader.RequireAsync(request.Id, [ApprovalMatrixTargets.StoredType(ApprovalMatrixTargets.PassiveInvoice)], cancellationToken).ConfigureAwait(false);
        matrix.Deactivate();
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
