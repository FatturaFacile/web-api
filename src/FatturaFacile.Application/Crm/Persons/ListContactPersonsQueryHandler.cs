// <copyright file="ListContactPersonsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Persons;

/// <summary>
/// Handles <see cref="ListContactPersonsQuery"/>.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="persons">The person repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListContactPersonsQueryHandler(IRepository<Contact> contacts, IRepository<ContactPerson> persons, IMapper mapper)
    : IRequestHandler<ListContactPersonsQuery, IReadOnlyList<ContactPersonDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ContactPersonDto>> Handle(ListContactPersonsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ContactPersonDto>> HandleCoreAsync(ListContactPersonsQuery query, CancellationToken cancellationToken)
    {
        if (!await contacts.AnyAsync(c => c.Id == query.ContactId, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(Contact), query.ContactId);
        }

        var contactId = query.ContactId;
        var role = string.IsNullOrWhiteSpace(query.Role) ? null : query.Role.Trim();
        var rows = await persons.ListAsync(p => p.ContactId == contactId && (role == null || p.Role == role), cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .OrderByDescending(p => p.IsPrimary)
                .ThenBy(p => p.LastName, StringComparer.Ordinal)
                .ThenBy(p => p.Id)
                .Select(mapper.Map<ContactPersonDto>),
        ];
    }
}
