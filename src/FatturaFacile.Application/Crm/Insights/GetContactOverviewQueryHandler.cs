// <copyright file="GetContactOverviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// Handles <see cref="GetContactOverviewQuery"/>.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="addresses">The address repository.</param>
/// <param name="persons">The person repository.</param>
/// <param name="walker">The hierarchy walker.</param>
/// <param name="ledger">The receivables ledger.</param>
public sealed class GetContactOverviewQueryHandler(
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses,
    IRepository<ContactPerson> persons,
    ContactHierarchyWalker walker,
    IContactLedger ledger)
    : IRequestHandler<GetContactOverviewQuery, ContactOverviewDto>
{
    /// <inheritdoc/>
    public Task<ContactOverviewDto> Handle(GetContactOverviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContactOverviewDto> HandleCoreAsync(GetContactOverviewQuery query, CancellationToken cancellationToken)
    {
        var id = query.ContactId;
        var contact = await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Contact), id);
        IReadOnlyCollection<Guid> scope = query.Group
            ? await walker.GroupIdsAsync(contact, cancellationToken).ConfigureAwait(false)
            : [id];
        var financials = await ledger.GetTotalsAsync(scope, cancellationToken).ConfigureAwait(false);
        return new ContactOverviewDto(
            new ContactSummaryDto(contact.Id, contact.DisplayName, contact.Type, contact.Country, contact.ParentId, contact.HierarchyType),
            query.Group,
            await addresses.CountAsync(a => a.ContactId == id, cancellationToken).ConfigureAwait(false),
            await persons.CountAsync(p => p.ContactId == id, cancellationToken).ConfigureAwait(false),
            await contacts.CountAsync(c => c.ParentId == id, cancellationToken).ConfigureAwait(false),
            financials);
    }
}
