// <copyright file="CreateProcurementApprovalMatrixCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Creates an approval matrix of purchase orders or requisitions (Laravel "ProcurementConfigurationController::storeMatrix").
/// </summary>
/// <param name="writer">The matrix writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateProcurementApprovalMatrixCommandHandler(ApprovalMatrixWriter writer, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateProcurementApprovalMatrixCommand, ApprovalMatrixDto>
{
    /// <inheritdoc />
    public Task<ApprovalMatrixDto> Handle(CreateProcurementApprovalMatrixCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ApprovalMatrixDto> HandleCoreAsync(CreateProcurementApprovalMatrixCommand request, CancellationToken cancellationToken)
    {
        var target = ProcurementInputs.Text(request.Input.Target.Value)!;
        var view = await writer.CreateAsync(ApprovalMatrixWriter.ProcurementCodePrefix(target), ApprovalMatrixTargets.StoredType(target), request.Input, withCurrency: true, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ApprovalMatrixPresenter.Procurement(view);
    }
}
