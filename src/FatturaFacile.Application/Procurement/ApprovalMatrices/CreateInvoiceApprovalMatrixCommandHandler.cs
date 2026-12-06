// <copyright file="CreateInvoiceApprovalMatrixCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Creates an approval matrix of supplier invoices (Laravel "InvoiceApprovalController::storeMatrix").
/// </summary>
/// <param name="writer">The matrix writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateInvoiceApprovalMatrixCommandHandler(ApprovalMatrixWriter writer, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateInvoiceApprovalMatrixCommand, InvoiceApprovalMatrixDto>
{
    /// <inheritdoc />
    public Task<InvoiceApprovalMatrixDto> Handle(CreateInvoiceApprovalMatrixCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoiceApprovalMatrixDto> HandleCoreAsync(CreateInvoiceApprovalMatrixCommand request, CancellationToken cancellationToken)
    {
        var view = await writer.CreateAsync(ApprovalMatrixWriter.InvoiceCodePrefix, ApprovalMatrixTargets.StoredType(ApprovalMatrixTargets.PassiveInvoice), request.Input, withCurrency: false, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ApprovalMatrixPresenter.Invoice(view);
    }
}
