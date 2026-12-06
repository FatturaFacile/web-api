// <copyright file="ListExpiringSupplierDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Handles <see cref="ListExpiringSupplierDocumentsQuery"/> (Laravel "SupplierQualificationService::expiringDocuments").
/// </summary>
/// <param name="documents">The supplier documents.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class ListExpiringSupplierDocumentsQueryHandler(IRepository<SupplierDocument> documents, ITenantCalendar calendar)
    : IRequestHandler<ListExpiringSupplierDocumentsQuery, IReadOnlyList<SupplierDocumentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SupplierDocumentDto>> Handle(ListExpiringSupplierDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SupplierDocumentDto>> HandleCoreAsync(ListExpiringSupplierDocumentsQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var horizon = today.AddDays(ProcurementInputs.WholeNumber(request.Days) ?? ListExpiringSupplierDocumentsQueryValidator.DefaultDays);
        var rows = await documents.ListAsync(d => d.ExpiresAt != null && d.ExpiresAt <= horizon, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(d => d.ExpiresAt).ThenBy(d => d.Id).Select(d => SupplierDocumentPresenter.Map(d, today))];
    }
}
