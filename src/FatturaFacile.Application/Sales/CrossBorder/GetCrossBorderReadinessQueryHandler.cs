// <copyright file="GetCrossBorderReadinessQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.CrossBorder;

/// <summary>
/// Handles <see cref="GetCrossBorderReadinessQuery"/>.
/// </summary>
/// <param name="invoices">The sales invoices.</param>
/// <param name="items">The invoice lines.</param>
/// <param name="tenants">The companies.</param>
/// <param name="contacts">The customers.</param>
public sealed class GetCrossBorderReadinessQueryHandler(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> items,
    IRepository<Tenant> tenants,
    IRepository<Contact> contacts)
    : IRequestHandler<GetCrossBorderReadinessQuery, CrossBorderReadinessDto>
{
    /// <inheritdoc />
    public Task<CrossBorderReadinessDto> Handle(GetCrossBorderReadinessQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.InvoiceId, cancellationToken);
    }

    private async Task<CrossBorderReadinessDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), id);
        var tenant = await tenants.GetByIdAsync(invoice.TenantId ?? Guid.Empty, cancellationToken).ConfigureAwait(false);
        var contact = await contacts.GetByIdAsync(invoice.ContactId, cancellationToken).ConfigureAwait(false);
        var lines = await items.ListAsync(i => i.InvoiceId == id, cancellationToken).ConfigureAwait(false);
        return CrossBorderReadinessRules.Check(tenant?.Country, contact?.Country, invoice.Incoterm, [.. lines.OrderBy(i => i.Position).ThenBy(i => i.Id)]);
    }
}
