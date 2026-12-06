// <copyright file="ListSupplierDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Lists the documents of a supplier, the nearest expiry date first and the documents without expiry last (Laravel
/// "SupplierQualificationController::documents").
/// </summary>
/// <param name="access">The supplier access.</param>
/// <param name="documents">The supplier documents.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class ListSupplierDocumentsQueryHandler(SupplierAccess access, IRepository<SupplierDocument> documents, ITenantCalendar calendar)
    : IRequestHandler<ListSupplierDocumentsQuery, IReadOnlyList<SupplierDocumentDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<SupplierDocumentDto>> Handle(ListSupplierDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SupplierDocumentDto>> HandleCoreAsync(ListSupplierDocumentsQuery request, CancellationToken cancellationToken)
    {
        var supplier = await access.RequireAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var rows = await documents.ListAsync(d => d.SupplierId == supplier.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(d => d.ExpiresAt is null).ThenBy(d => d.ExpiresAt).ThenBy(d => d.Id).Select(d => SupplierDocumentPresenter.Map(d, today))];
    }
}
