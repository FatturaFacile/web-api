// <copyright file="SaveContactPersonCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Persons;

/// <summary>
/// Handles <see cref="SaveContactPersonCommand"/>: marking a person as primary clears the flag of the others.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="persons">The person repository.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveContactPersonCommandHandler(
    IRepository<Contact> contacts,
    IRepository<ContactPerson> persons,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveContactPersonCommand, ContactPersonDto>
{
    /// <inheritdoc/>
    public Task<ContactPersonDto> Handle(SaveContactPersonCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(ContactPerson person, SaveContactPersonCommand command)
    {
        if (command.FirstName.HasValue || command.LastName.HasValue || command.JobTitle.HasValue)
        {
            person.SetIdentity(
                command.FirstName.Or(person.FirstName),
                command.LastName.Or(person.LastName)!,
                command.JobTitle.Or(person.JobTitle));
        }

        if (command.Role.HasValue)
        {
            person.SetRole(command.Role.Value);
        }

        if (command.Email.HasValue || command.Phone.HasValue || command.Mobile.HasValue || command.Language.HasValue)
        {
            person.SetChannels(
                command.Email.Or(person.Email),
                command.Phone.Or(person.Phone),
                command.Mobile.Or(person.Mobile),
                command.Language.Or(person.Language));
        }

        if (command.Notes.HasValue)
        {
            person.SetNotes(command.Notes.Value);
        }

        if (command.IsPrimary.HasValue)
        {
            person.SetPrimary(command.IsPrimary.Value ?? false);
        }
    }

    private async Task<ContactPersonDto> HandleCoreAsync(SaveContactPersonCommand command, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(command.ContactId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Contact), command.ContactId);

        ContactPerson person;
        if (command.PersonId is { } personId)
        {
            person = await persons.GetByIdAsync(personId, cancellationToken).ConfigureAwait(false) is { } found && found.ContactId == contact.Id
                ? found
                : throw EntityNotFoundException.For(nameof(ContactPerson), personId);
            Apply(person, command);
        }
        else
        {
            person = new ContactPerson(contact.Id, command.LastName.Value!);
            person.AssignTenant(contact.TenantId ?? tenants.TenantId);
            Apply(person, command);
            await persons.AddAsync(person, cancellationToken).ConfigureAwait(false);
        }

        if (person.IsPrimary)
        {
            var others = await persons.ListAsync(p => p.ContactId == contact.Id && p.IsPrimary && p.Id != person.Id, cancellationToken).ConfigureAwait(false);
            foreach (var other in others)
            {
                other.SetPrimary(isPrimary: false);
                persons.Update(other);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ContactPersonDto>(person);
    }
}
