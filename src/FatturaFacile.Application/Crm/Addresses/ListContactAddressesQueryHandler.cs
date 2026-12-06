// <copyright file="ListContactAddressesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Addresses;

/// <summary>
/// Handles <see cref="ListContactAddressesQuery"/>.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="addresses">The address repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListContactAddressesQueryHandler(IRepository<Contact> contacts, IRepository<ContactAddress> addresses, IMapper mapper)
    : IRequestHandler<ListContactAddressesQuery, IReadOnlyList<ContactAddressDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ContactAddressDto>> Handle(ListContactAddressesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ContactAddressDto>> HandleCoreAsync(ListContactAddressesQuery query, CancellationToken cancellationToken)
    {
        if (!await contacts.AnyAsync(c => c.Id == query.ContactId, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(Contact), query.ContactId);
        }

        var contactId = query.ContactId;
        var type = string.IsNullOrWhiteSpace(query.Type) ? null : query.Type.Trim();
        var rows = await addresses.ListAsync(a => a.ContactId == contactId && (type == null || a.Type == type), cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .OrderByDescending(a => a.IsDefault)
                .ThenBy(a => a.CreatedAt)
                .ThenBy(a => a.Id)
                .Select(mapper.Map<ContactAddressDto>),
        ];
    }
}
