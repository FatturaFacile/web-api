// <copyright file="GetContactQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// Handles <see cref="GetContactQuery"/>.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="addresses">The address repository.</param>
/// <param name="persons">The person repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetContactQueryHandler(
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses,
    IRepository<ContactPerson> persons,
    IMapper mapper)
    : IRequestHandler<GetContactQuery, ContactDto>
{
    /// <inheritdoc/>
    public Task<ContactDto> Handle(GetContactQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<ContactDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Contact), id);
        var storedAddresses = await addresses.ListAsync(a => a.ContactId == id, cancellationToken).ConfigureAwait(false);
        var storedPersons = await persons.ListAsync(p => p.ContactId == id, cancellationToken).ConfigureAwait(false);
        return ContactProjection.Assemble(mapper, contact, storedAddresses, storedPersons);
    }
}
