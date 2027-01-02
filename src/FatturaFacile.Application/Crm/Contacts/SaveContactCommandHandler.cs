// <copyright file="SaveContactCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Automation;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// Handles <see cref="SaveContactCommand"/>: the supplied fields are applied and the optional "address" creates or
/// updates the default billing address.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="addresses">The address repository.</param>
/// <param name="persons">The person repository.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="automation">The automation triggers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveContactCommandHandler(
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses,
    IRepository<ContactPerson> persons,
    ITenantProvider tenants,
    CrmAutomationEnroller automation,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveContactCommand, ContactDto>
{
    /// <inheritdoc/>
    public Task<ContactDto> Handle(SaveContactCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Upper(string? country) => country!.Trim().ToUpperInvariant();

    private static bool Flag(Optional<bool?> value, bool current) => value.HasValue ? value.Value ?? false : current;

    private static void Apply(Contact contact, SaveContactCommand command)
    {
        if (command.Type.HasValue)
        {
            contact.ChangeType(command.Type.Value!);
        }

        if (command.Country.HasValue)
        {
            contact.ChangeCountry(Upper(command.Country.Value));
        }

        if (command.LegalType.HasValue || command.CompanyName.HasValue || command.FirstName.HasValue || command.LastName.HasValue)
        {
            contact.SetLegalProfile(
                command.LegalType.Or(contact.LegalType),
                command.CompanyName.Or(contact.CompanyName),
                command.FirstName.Or(contact.FirstName),
                command.LastName.Or(contact.LastName));
        }

        if (command.Email.HasValue || command.Phone.HasValue)
        {
            contact.SetChannels(command.Email.Or(contact.Email), command.Phone.Or(contact.Phone));
        }

        ApplyIdentifiers(contact, command);
        ApplyCommercial(contact, command);
        ApplyRegistry(contact, command);
    }

    private static void ApplyIdentifiers(Contact contact, SaveContactCommand command)
    {
        if (command.VatNumber.HasValue || command.FiscalCode.HasValue || command.UidNumber.HasValue || command.EoriNumber.HasValue)
        {
            contact.SetFiscalIdentifiers(
                command.VatNumber.Or(contact.VatNumber),
                command.FiscalCode.Or(contact.FiscalCode),
                command.UidNumber.Or(contact.UidNumber),
                command.EoriNumber.Or(contact.EoriNumber));
        }

        if (command.SdiCode.HasValue || command.Pec.HasValue || command.DefaultIncoterm.HasValue)
        {
            contact.SetInvoicing(
                command.SdiCode.Or(contact.SdiCode),
                command.Pec.Or(contact.Pec),
                command.DefaultIncoterm.Or(contact.DefaultIncoterm));
        }

        if (command.IsPublicAdministration.HasValue || command.IsHealthcareEntity.HasValue)
        {
            contact.SetPublicSector(
                Flag(command.IsPublicAdministration, contact.IsPublicAdministration),
                Flag(command.IsHealthcareEntity, contact.IsHealthcareEntity));
        }
    }

    private static void ApplyCommercial(Contact contact, SaveContactCommand command)
    {
        if (command.Iban.HasValue || command.QrIban.HasValue)
        {
            contact.SetBanking(command.Iban.Or(contact.Iban), command.QrIban.Or(contact.QrIban));
        }

        if (command.PaymentTermsDays.HasValue)
        {
            contact.SetPaymentTermsDays(command.PaymentTermsDays.Value);
        }

        if (command.DocumentLanguage.HasValue)
        {
            contact.SetDocumentLanguage(command.DocumentLanguage.Value);
        }

        if (command.PriceListId.HasValue || command.PaymentTermId.HasValue)
        {
            contact.SetCommercialTerms(command.PriceListId.Or(contact.PriceListId), command.PaymentTermId.Or(contact.PaymentTermId));
        }

        if (command.ParentId.HasValue || command.HierarchyType.HasValue)
        {
            contact.SetParent(command.ParentId.Or(contact.ParentId), command.HierarchyType.Or(contact.HierarchyType));
        }

        if (command.EbillOptInPreferred.HasValue)
        {
            contact.SetEbillOptIn(command.EbillOptInPreferred.Value ?? true);
        }
    }

    private static bool ChangesRegistryIdentity(SaveContactCommand command) =>
        command.RegistrySource.HasValue || command.ReaNumberProvince.HasValue || command.ShareCapital.HasValue;

    private static bool ChangesRegistryStatus(SaveContactCommand command) =>
        command.LegalForm.HasValue || command.VatActiveStatus.HasValue || command.RegistryLastVerifiedAt.HasValue;

    private static void ApplyRegistry(Contact contact, SaveContactCommand command)
    {
        if (ChangesRegistryIdentity(command) || ChangesRegistryStatus(command))
        {
            contact.SetRegistry(
                command.RegistrySource.Or(contact.RegistrySource),
                command.ReaNumberProvince.Or(contact.ReaNumberProvince),
                command.ShareCapital.Or(contact.ShareCapital),
                command.LegalForm.Or(contact.LegalForm),
                command.VatActiveStatus.Or(contact.VatActiveStatus),
                command.RegistryLastVerifiedAt.Or(contact.RegistryLastVerifiedAt));
        }
    }

    private async Task<ContactDto> HandleCoreAsync(SaveContactCommand command, CancellationToken cancellationToken)
    {
        Contact contact;
        if (command.Id is { } id)
        {
            contact = await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(Contact), id);
            Apply(contact, command);
        }
        else
        {
            contact = new Contact(command.Type.Value!, Upper(command.Country.Value));
            Apply(contact, command);
            await contacts.AddAsync(contact, cancellationToken).ConfigureAwait(false);
        }

        if (command.Address.Value is { IsEmpty: false } input)
        {
            await SaveAddressAsync(contact, input, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (command.Id is null)
        {
            _ = await automation.EnrollFromTriggerAsync(CrmAutomationTriggers.ContactCreated, contact.Id, leadId: null, cancellationToken).ConfigureAwait(false);
        }

        var storedAddresses = await addresses.ListAsync(a => a.ContactId == contact.Id, cancellationToken).ConfigureAwait(false);
        var storedPersons = await persons.ListAsync(p => p.ContactId == contact.Id, cancellationToken).ConfigureAwait(false);
        return ContactProjection.Assemble(mapper, contact, storedAddresses, storedPersons);
    }

    private async Task SaveAddressAsync(Contact contact, ContactAddressInput input, CancellationToken cancellationToken)
    {
        var current = await addresses.ListAsync(
            a => a.ContactId == contact.Id && a.Type == ContactAddressTypes.Billing,
            cancellationToken).ConfigureAwait(false);
        var target = current.FirstOrDefault(a => a.IsDefault) ?? current.OrderBy(a => a.CreatedAt).FirstOrDefault();
        if (target is null)
        {
            target = new ContactAddress(contact.Id, input.Street!, input.PostalCode!, input.City!, Upper(input.Country));
            target.AssignTenant(contact.TenantId ?? tenants.TenantId);
            target.SetLocation(input.Street!, input.HouseNumber, input.PostalCode!, input.City!, input.StateCanton, Upper(input.Country));
            target.SetDefault(isDefault: true);
            await addresses.AddAsync(target, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            target.SetLocation(input.Street!, input.HouseNumber, input.PostalCode!, input.City!, input.StateCanton, Upper(input.Country));
            addresses.Update(target);
        }
    }
}
