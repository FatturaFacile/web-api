// <copyright file="DeleteContactCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// Handles <see cref="DeleteContactCommand"/>.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="addresses">The address repository.</param>
/// <param name="persons">The person repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteContactCommandHandler(
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses,
    IRepository<ContactPerson> persons,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteContactCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteContactCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Contact), id);
        foreach (var address in await addresses.ListAsync(a => a.ContactId == id, cancellationToken).ConfigureAwait(false))
        {
            addresses.Remove(address);
        }

        foreach (var person in await persons.ListAsync(p => p.ContactId == id, cancellationToken).ConfigureAwait(false))
        {
            persons.Remove(person);
        }

        foreach (var child in await contacts.ListAsync(c => c.ParentId == id, cancellationToken).ConfigureAwait(false))
        {
            child.SetParent(parentId: null, hierarchyType: null);
            contacts.Update(child);
        }

        contacts.Remove(contact);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
