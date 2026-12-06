// <copyright file="SaveContactAddressCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Addresses;

/// <summary>
/// Handles <see cref="SaveContactAddressCommand"/>: marking an address as default clears the flag of the other
/// addresses of the same type, and the first address of a type becomes its default.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="addresses">The address repository.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveContactAddressCommandHandler(
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveContactAddressCommand, ContactAddressDto>
{
    /// <inheritdoc/>
    public Task<ContactAddressDto> Handle(SaveContactAddressCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Upper(string? country) => country!.Trim().ToUpperInvariant();

    private static bool ChangesLocation(SaveContactAddressCommand command) =>
        ChangesStreetLine(command) || ChangesCityLine(command);

    private static bool ChangesStreetLine(SaveContactAddressCommand command) =>
        command.Street.HasValue || command.HouseNumber.HasValue || command.PostalCode.HasValue;

    private static bool ChangesCityLine(SaveContactAddressCommand command) =>
        command.City.HasValue || command.StateCanton.HasValue || command.Country.HasValue;

    private static void ApplyDetails(ContactAddress address, SaveContactAddressCommand command)
    {
        if (command.Type.HasValue)
        {
            address.SetType(command.Type.Value);
        }

        if (command.Label.HasValue || command.RecipientName.HasValue || command.Notes.HasValue)
        {
            address.SetDescription(
                command.Label.Or(address.Label),
                command.RecipientName.Or(address.RecipientName),
                command.Notes.Or(address.Notes));
        }

        if (ChangesLocation(command))
        {
            address.SetLocation(
                command.Street.Or(address.Street)!,
                command.HouseNumber.Or(address.HouseNumber),
                command.PostalCode.Or(address.PostalCode)!,
                command.City.Or(address.City)!,
                command.StateCanton.Or(address.StateCanton),
                command.Country.HasValue ? Upper(command.Country.Value) : address.Country);
        }
    }

    private async Task<ContactAddressDto> HandleCoreAsync(SaveContactAddressCommand command, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(command.ContactId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Contact), command.ContactId);

        ContactAddress address;
        if (command.AddressId is { } addressId)
        {
            address = await addresses.GetByIdAsync(addressId, cancellationToken).ConfigureAwait(false) is { } found && found.ContactId == contact.Id
                ? found
                : throw EntityNotFoundException.For(nameof(ContactAddress), addressId);
            ApplyDetails(address, command);
        }
        else
        {
            address = new ContactAddress(contact.Id, command.Street.Value!, command.PostalCode.Value!, command.City.Value!, Upper(command.Country.Value));
            address.AssignTenant(contact.TenantId ?? tenants.TenantId);
            ApplyDetails(address, command);
            await addresses.AddAsync(address, cancellationToken).ConfigureAwait(false);
        }

        var siblings = await addresses.ListAsync(a => a.ContactId == contact.Id && a.Id != address.Id, cancellationToken).ConfigureAwait(false);
        var isDefault = command.IsDefault.HasValue
            ? command.IsDefault.Value ?? false
            : address.IsDefault || (command.AddressId is null && !siblings.Any(a => string.Equals(a.Type, address.Type, StringComparison.Ordinal)));
        address.SetDefault(isDefault);
        if (isDefault)
        {
            DemoteSiblings(siblings, address.Type);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ContactAddressDto>(address);
    }

    private void DemoteSiblings(IEnumerable<ContactAddress> siblings, string type)
    {
        foreach (var other in siblings.Where(a => a.IsDefault && string.Equals(a.Type, type, StringComparison.Ordinal)))
        {
            other.SetDefault(isDefault: false);
            addresses.Update(other);
        }
    }
}
