// <copyright file="CreateQuickPosCustomerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="CreateQuickPosCustomerCommand"/>.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="addresses">The addresses.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateQuickPosCustomerCommandHandler(IRepository<Contact> contacts, IRepository<ContactAddress> addresses, ITenantProvider tenants, IUnitOfWork unitOfWork) : IRequestHandler<CreateQuickPosCustomerCommand, PosCustomerDto>
{
    /// <inheritdoc/>
    public Task<PosCustomerDto> Handle(CreateQuickPosCustomerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? Upper(string? value) => Clean(value)?.ToUpperInvariant();

    private async Task<PosCustomerDto> HandleCoreAsync(CreateQuickPosCustomerCommand request, CancellationToken cancellationToken)
    {
        var vat = Contact.NormalizeIdentifier(request.VatNumber);
        var fiscalCode = Contact.NormalizeIdentifier(request.FiscalCode);
        var uid = Contact.NormalizeIdentifier(request.UidNumber);
        if (await FindAsync(vat, fiscalCode, uid, cancellationToken).ConfigureAwait(false) is { } known)
        {
            return PosCustomerRows.From(known);
        }

        var country = Upper(request.Country) ?? "IT";
        var contact = new Contact(ContactTypes.Customer, country);
        contact.SetLegalProfile(legalType: null, Clean(request.CompanyName), Clean(request.FirstName), Clean(request.LastName));
        contact.SetChannels(Clean(request.Email), phone: null);
        contact.SetFiscalIdentifiers(vat, fiscalCode, uid, eoriNumber: null);
        contact.SetInvoicing(Clean(request.SdiCode), Clean(request.Pec), defaultIncoterm: null);
        await contacts.AddAsync(contact, cancellationToken).ConfigureAwait(false);
        if (request.Address is { } input)
        {
            var addressCountry = Upper(input.Country) ?? country;
            var address = new ContactAddress(contact.Id, input.Street!, input.PostalCode!, input.City!, addressCountry);
            address.AssignTenant(tenants.TenantId);
            address.SetLocation(input.Street!, input.HouseNumber, input.PostalCode!, input.City!, input.StateCanton, addressCountry);
            address.SetDefault(isDefault: true);
            await addresses.AddAsync(address, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PosCustomerRows.From(contact);
    }

    private async Task<Contact?> FindAsync(string? vat, string? fiscalCode, string? uid, CancellationToken cancellationToken)
    {
        // One lookup per identifier: the VAT number wins over the tax code, which wins over the UID.
        Contact? found = null;
        if (vat is not null)
        {
            found = (await contacts.ListAsync(c => c.VatNumber == vat, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        }

        if (found is null && fiscalCode is not null)
        {
            found = (await contacts.ListAsync(c => c.FiscalCode == fiscalCode, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        }

        if (found is null && uid is not null)
        {
            found = (await contacts.ListAsync(c => c.UidNumber == uid, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        }

        return found;
    }
}
