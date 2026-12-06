// <copyright file="ExpireSupplierQualificationsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Handles <see cref="ExpireSupplierQualificationsCommand"/> (Laravel "SupplierQualificationService::expireQualifications"). The
/// audit ledger of Laravel is not ported.
/// </summary>
/// <param name="suppliers">The suppliers.</param>
/// <param name="documents">The supplier documents.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExpireSupplierQualificationsCommandHandler(IRepository<Supplier> suppliers, IRepository<SupplierDocument> documents, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<ExpireSupplierQualificationsCommand, ExpiredQualificationsDto>
{
    /// <inheritdoc/>
    public Task<ExpiredQualificationsDto> Handle(ExpireSupplierQualificationsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ExpiredQualificationsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var lapsed = await documents.ListAsync(d => d.IsMandatory && d.ExpiresAt != null && d.ExpiresAt < today, cancellationToken).ConfigureAwait(false);
        var supplierIds = lapsed.Select(d => d.SupplierId).Distinct().ToList();
        if (supplierIds.Count == 0)
        {
            return new ExpiredQualificationsDto(0);
        }

        var rows = await suppliers.ListAsync(s => supplierIds.Contains(s.Id), cancellationToken).ConfigureAwait(false);
        var expiring = rows.Where(s => SupplierQualificationStatuses.CanOrder(s.QualificationStatus)).ToList();
        foreach (var supplier in expiring)
        {
            supplier.ExpireQualification();
            suppliers.Update(supplier);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ExpiredQualificationsDto(expiring.Count);
    }
}
