// <copyright file="DeleteProcurementApprovalMatrixCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Takes a matrix of purchase orders or requisitions out of force and soft-deletes it (Laravel
/// "ProcurementConfigurationController::destroyMatrix"); workflows already running keep their levels.
/// </summary>
/// <param name="reader">The matrix reader.</param>
/// <param name="matrices">The matrices.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteProcurementApprovalMatrixCommandHandler(ApprovalMatrixReader reader, IRepository<ApprovalMatrix> matrices, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteProcurementApprovalMatrixCommand, bool>
{
    /// <inheritdoc />
    public Task<bool> Handle(DeleteProcurementApprovalMatrixCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteProcurementApprovalMatrixCommand request, CancellationToken cancellationToken)
    {
        string[] types = [.. ApprovalMatrixTargets.ProcurementAliases.Select(ApprovalMatrixTargets.StoredType)];
        var matrix = await reader.RequireAsync(request.Id, types, cancellationToken).ConfigureAwait(false);
        matrix.Deactivate();
        matrices.Remove(matrix);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
