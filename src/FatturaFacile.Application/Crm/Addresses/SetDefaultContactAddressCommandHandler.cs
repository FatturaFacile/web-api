// <copyright file="SetDefaultContactAddressCommandHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="SetDefaultContactAddressCommand"/>.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="addresses">The address repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SetDefaultContactAddressCommandHandler(
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SetDefaultContactAddressCommand, ContactAddressDto>
{
    /// <inheritdoc/>
    public Task<ContactAddressDto> Handle(SetDefaultContactAddressCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContactAddressDto> HandleCoreAsync(SetDefaultContactAddressCommand command, CancellationToken cancellationToken)
    {
        if (!await contacts.AnyAsync(c => c.Id == command.ContactId, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(Contact), command.ContactId);
        }

        var address = await addresses.GetByIdAsync(command.AddressId, cancellationToken).ConfigureAwait(false) is { } found && found.ContactId == command.ContactId
            ? found
            : throw EntityNotFoundException.For(nameof(ContactAddress), command.AddressId);
        var type = address.Type;
        var others = await addresses.ListAsync(
            a => a.ContactId == command.ContactId && a.Type == type && a.IsDefault && a.Id != command.AddressId,
            cancellationToken).ConfigureAwait(false);
        foreach (var other in others)
        {
            other.SetDefault(isDefault: false);
            addresses.Update(other);
        }

        address.SetDefault(isDefault: true);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ContactAddressDto>(address);
    }
}
