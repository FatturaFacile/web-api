// <copyright file="UpdateSupplierQualificationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Sets the qualification of a supplier (Laravel "SupplierQualificationService::setStatus"): a status that lets the supplier
/// order is refused while a mandatory document is expired, and it stamps the qualification day.
/// </summary>
/// <param name="access">The supplier access.</param>
/// <param name="documents">The supplier documents.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateSupplierQualificationCommandHandler(SupplierAccess access, IRepository<SupplierDocument> documents, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateSupplierQualificationCommand, SupplierDto>
{
    /// <inheritdoc />
    public Task<SupplierDto> Handle(UpdateSupplierQualificationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierDto> HandleCoreAsync(UpdateSupplierQualificationCommand request, CancellationToken cancellationToken)
    {
        var supplier = await access.RequireAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        var status = ProcurementInputs.Text(input.QualificationStatus.Value)!;
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        if (SupplierQualificationStatuses.CanOrder(status))
        {
            var supplierId = supplier.Id;
            var expired = await documents.AnyAsync(d => d.SupplierId == supplierId && d.IsMandatory && d.ExpiresAt != null && d.ExpiresAt < today, cancellationToken).ConfigureAwait(false);
            if (expired)
            {
                throw ProcurementErrors.MandatoryDocumentExpired();
            }
        }

        supplier.SetTolerances(
            input.OverReceiptTolerancePercent.HasValue ? input.OverReceiptTolerancePercent.Value : supplier.OverReceiptTolerancePercent,
            input.PriceTolerancePercent.HasValue ? input.PriceTolerancePercent.Value : supplier.PriceTolerancePercent);
        supplier.Qualify(status, ProcurementInputs.StrictDay(input.ReviewDate.Value), today);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await access.PresentAsync(supplier, cancellationToken).ConfigureAwait(false);
    }
}
