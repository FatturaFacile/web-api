// <copyright file="DeleteContactAddressCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Addresses;

/// <summary>
/// Handles <see cref="DeleteContactAddressCommand"/>.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="addresses">The address repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteContactAddressCommandHandler(IRepository<Contact> contacts, IRepository<ContactAddress> addresses, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteContactAddressCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteContactAddressCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteContactAddressCommand command, CancellationToken cancellationToken)
    {
        if (!await contacts.AnyAsync(c => c.Id == command.ContactId, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(Contact), command.ContactId);
        }

        var address = await addresses.GetByIdAsync(command.AddressId, cancellationToken).ConfigureAwait(false) is { } found && found.ContactId == command.ContactId
            ? found
            : throw EntityNotFoundException.For(nameof(ContactAddress), command.AddressId);
        var wasDefault = address.IsDefault;
        var type = address.Type;
        addresses.Remove(address);

        if (wasDefault)
        {
            var next = (await addresses.ListAsync(a => a.ContactId == command.ContactId && a.Type == type && a.Id != command.AddressId, cancellationToken).ConfigureAwait(false))
                .OrderBy(a => a.CreatedAt)
                .ThenBy(a => a.Id)
                .FirstOrDefault();
            if (next is not null)
            {
                next.SetDefault(isDefault: true);
                addresses.Update(next);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
