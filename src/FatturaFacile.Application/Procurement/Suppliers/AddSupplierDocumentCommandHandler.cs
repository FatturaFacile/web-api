// <copyright file="AddSupplierDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Registers a document of a supplier (Laravel "SupplierQualificationService::addDocument").
/// </summary>
/// <param name="access">The supplier access.</param>
/// <param name="documents">The supplier documents.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddSupplierDocumentCommandHandler(SupplierAccess access, IRepository<SupplierDocument> documents, ITenantProvider tenants, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<AddSupplierDocumentCommand, SupplierDocumentDto>
{
    /// <inheritdoc />
    public Task<SupplierDocumentDto> Handle(AddSupplierDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierDocumentDto> HandleCoreAsync(AddSupplierDocumentCommand request, CancellationToken cancellationToken)
    {
        var supplier = await access.RequireAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        var document = new SupplierDocument(supplier.Id, ProcurementInputs.Text(input.DocumentType.Value)!);
        document.AssignTenant(tenants.TenantId);
        document.Describe(
            ProcurementInputs.Text(input.Reference.Value),
            ProcurementInputs.StrictDay(input.IssuedAt.Value),
            ProcurementInputs.StrictDay(input.ExpiresAt.Value),
            input.IsMandatory.Value == true,
            input.AttachmentId.Value,
            ProcurementInputs.Text(input.Notes.Value));
        await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return SupplierDocumentPresenter.Map(document, today);
    }
}
