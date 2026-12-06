// <copyright file="DeleteContactPersonCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Persons;

/// <summary>
/// Handles <see cref="DeleteContactPersonCommand"/>.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="persons">The person repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteContactPersonCommandHandler(IRepository<Contact> contacts, IRepository<ContactPerson> persons, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteContactPersonCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteContactPersonCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteContactPersonCommand command, CancellationToken cancellationToken)
    {
        if (!await contacts.AnyAsync(c => c.Id == command.ContactId, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(Contact), command.ContactId);
        }

        var person = await persons.GetByIdAsync(command.PersonId, cancellationToken).ConfigureAwait(false) is { } found && found.ContactId == command.ContactId
            ? found
            : throw EntityNotFoundException.For(nameof(ContactPerson), command.PersonId);
        var wasPrimary = person.IsPrimary;
        persons.Remove(person);

        if (wasPrimary)
        {
            var next = (await persons.ListAsync(p => p.ContactId == command.ContactId && p.Id != command.PersonId, cancellationToken).ConfigureAwait(false))
                .OrderBy(p => p.CreatedAt)
                .ThenBy(p => p.Id)
                .FirstOrDefault();
            if (next is not null)
            {
                next.SetPrimary(isPrimary: true);
                persons.Update(next);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
