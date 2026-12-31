// <copyright file="ListChildcareFamilyInvoicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="ListChildcareFamilyInvoicesQuery"/>.</summary>
/// <param name="family">The family behind the token.</param>
/// <param name="bills">The monthly bills.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListChildcareFamilyInvoicesQueryHandler(
    ChildcareFamilyAccess family,
    IRepository<ChildcareMonthlyBill> bills,
    IRepository<Invoice> invoices,
    IMapper mapper)
    : IRequestHandler<ListChildcareFamilyInvoicesQuery, IReadOnlyList<ChildcareFamilyInvoiceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ChildcareFamilyInvoiceDto>> Handle(ListChildcareFamilyInvoicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ChildcareFamilyInvoiceDto>> HandleCoreAsync(ListChildcareFamilyInvoicesQuery request, CancellationToken cancellationToken)
    {
        var guardian = await family.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var childIds = (await family.ChildrenAsync(guardian.Id, cancellationToken).ConfigureAwait(false)).Select(c => c.Id).ToList();
        var billed = await bills.ListAsync(b => childIds.Contains(b.ChildId) && b.InvoiceId != null, cancellationToken).ConfigureAwait(false);
        var ids = billed.Select(b => b.InvoiceId!.Value).ToList();
        var found = await invoices.ListAsync(i => ids.Contains(i.Id) && i.ContactId == guardian.Id, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(i => i.Date).ThenByDescending(i => i.InvoiceNumber, StringComparer.Ordinal).Select(mapper.Map<ChildcareFamilyInvoiceDto>)];
    }
}
