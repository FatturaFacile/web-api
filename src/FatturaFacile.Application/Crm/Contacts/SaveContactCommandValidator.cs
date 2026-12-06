// <copyright file="SaveContactCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// Validates <see cref="SaveContactCommand"/> with the rules of Laravel "StoreContactRequest" and "UpdateContactRequest"
/// (on update every field is "sometimes").
/// </summary>
public sealed partial class SaveContactCommandValidator : OptionalFieldValidator<SaveContactCommand>
{
    private readonly IRepository<Contact> _contacts;
    private readonly IRepository<PriceList> _priceLists;
    private readonly IRepository<PaymentTerm> _paymentTerms;
    private readonly ContactLoopGuard _loopGuard;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveContactCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contact repository.</param>
    /// <param name="priceLists">The price list repository.</param>
    /// <param name="paymentTerms">The payment term repository.</param>
    /// <param name="loopGuard">The hierarchy loop guard.</param>
    public SaveContactCommandValidator(
        IRepository<Contact> contacts,
        IRepository<PriceList> priceLists,
        IRepository<PaymentTerm> paymentTerms,
        ContactLoopGuard loopGuard)
    {
        _contacts = contacts;
        _priceLists = priceLists;
        _paymentTerms = paymentTerms;
        _loopGuard = loopGuard;

        RequiredChoice(c => c.Type, "type", ContactTypes.All, IsCreate);
        _ = RuleFor(c => c.Country.Value)
            .Must(country => country is not null && CountryPattern.IsMatch(country))
            .WithMessage("The country field format is invalid.")
            .When(c => IsCreate(c) || c.Country.HasValue)
            .OverridePropertyName("country");
        Choice(c => c.LegalType, "legal_type", [LegalTypes.Company, LegalTypes.Person]);
        RequiredText(c => c.CompanyName, "company_name", Contact.CompanyNameMaxLength, c => HasLegalType(c, LegalTypes.Company), "The company name field is required when legal type is company.");
        Text(c => c.FirstName, "first_name", Contact.PersonNameMaxLength);
        RequiredText(c => c.LastName, "last_name", Contact.PersonNameMaxLength, c => HasLegalType(c, LegalTypes.Person), "The last name field is required when legal type is person.");
        Email(c => c.Email, "email", Contact.EmailMaxLength);
        Text(c => c.Phone, "phone", Contact.PhoneMaxLength);
        Choice(c => c.DocumentLanguage, "document_language", ContactRegistryValues.DocumentLanguages);
        Text(c => c.Iban, "iban", Contact.IbanMaxLength);
        Text(c => c.QrIban, "qr_iban", Contact.IbanMaxLength);
        Choice(c => c.RegistrySource, "registry_source", ContactRegistryValues.Sources);
        Text(c => c.ReaNumberProvince, "rea_number_province", Contact.ReaMaxLength);
        AtLeast(c => c.ShareCapital, "share_capital", 0m);
        Choice(c => c.LegalForm, "legal_form", ContactRegistryValues.LegalForms);
        Choice(c => c.VatActiveStatus, "vat_active_status", ContactRegistryValues.VatActiveStatuses);
        AtLeast(c => c.PaymentTermsDays, "payment_terms_days", 0);

        Identifier(c => c.VatNumber, "vat_number");
        Identifier(c => c.FiscalCode, "fiscal_code");
        Identifier(c => c.UidNumber, "uid_number");
        Identifier(c => c.EoriNumber, "eori_number");
        Text(c => c.SdiCode, "sdi_code", Contact.SdiCodeMaxLength);
        Email(c => c.Pec, "pec", Contact.EmailMaxLength);
        Text(c => c.DefaultIncoterm, "default_incoterm", Contact.IncotermMaxLength);
        Text(c => c.HierarchyType, "hierarchy_type", Contact.HierarchyTypeMaxLength);

        _ = When(c => c.PriceListId.Value is not null, () =>
            RuleFor(c => c.PriceListId.Value)
                .MustAsync((id, cancellationToken) => _priceLists.AnyAsync(list => list.Id == id, cancellationToken))
                .WithMessage("The selected price list id is invalid.")
                .OverridePropertyName("price_list_id"));
        _ = When(c => c.PaymentTermId.Value is not null, () =>
            RuleFor(c => c.PaymentTermId.Value)
                .MustAsync((id, cancellationToken) => _paymentTerms.AnyAsync(term => term.Id == id, cancellationToken))
                .WithMessage("The selected payment term id is invalid.")
                .OverridePropertyName("payment_term_id"));
        _ = When(c => c.ParentId.Value is not null, () =>
            RuleFor(c => c.ParentId.Value)
                .MustAsync((id, cancellationToken) => _contacts.AnyAsync(contact => contact.Id == id, cancellationToken))
                .WithMessage("The selected parent id is invalid.")
                .OverridePropertyName("parent_id"));
        _ = RuleFor(c => c.ParentId.Value).CustomAsync(CheckLoopAsync);

        _ = When(c => c.Address.Value is { IsEmpty: false }, () => RuleFor(c => c.Address.Value).Custom(ValidateAddress));
    }

    [GeneratedRegex("^[A-Za-z]{2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CountryPattern { get; }

    private static bool IsCreate(SaveContactCommand command) => command.Id is null;

    private static bool HasLegalType(SaveContactCommand command, string legalType) =>
        string.Equals(command.LegalType.Value, legalType, StringComparison.Ordinal);

    private static void ValidateAddress(ContactAddressInput? address, ValidationContext<SaveContactCommand> context)
    {
        RequireAddressField(context, "street", address!.Street, ContactAddress.TextMaxLength);
        RequireAddressField(context, "postal_code", address.PostalCode, ContactAddress.CodeMaxLength);
        RequireAddressField(context, "city", address.City, ContactAddress.TextMaxLength);
        if (string.IsNullOrWhiteSpace(address.Country))
        {
            context.AddFailure("address.country", "The address.country field is required when address is present.");
        }
        else if (address.Country.Trim().Length != 2)
        {
            context.AddFailure("address.country", "The address.country field must be 2 characters.");
        }
    }

    private static void RequireAddressField(ValidationContext<SaveContactCommand> context, string field, string? value, int max)
    {
        var key = "address." + field;
        if (string.IsNullOrWhiteSpace(value))
        {
            context.AddFailure(key, $"The {key.Replace('_', ' ')} field is required when address is present.");
        }
        else if (value.Length > max)
        {
            context.AddFailure(key, $"The {key.Replace('_', ' ')} field must not be greater than {max.ToString(System.Globalization.CultureInfo.InvariantCulture)} characters.");
        }
    }

    private void Identifier(Func<SaveContactCommand, Optional<string?>> get, string field)
    {
        _ = RuleFor(c => get(c).Value)
            .Must(value => Contact.NormalizeIdentifier(value) is not { Length: > Contact.IdentifierMaxLength })
            .WithMessage($"The {Label(field)} field must not be greater than {Contact.IdentifierMaxLength.ToString(System.Globalization.CultureInfo.InvariantCulture)} characters.")
            .When(c => get(c).HasValue)
            .OverridePropertyName(field);
    }

    private async Task CheckLoopAsync(Guid? parent, ValidationContext<SaveContactCommand> context, CancellationToken cancellationToken)
    {
        if (context.InstanceToValidate.Id is not { } id || parent is not { } parentId)
        {
            return;
        }

        if (await _loopGuard.WouldLoopAsync(id, parentId, cancellationToken).ConfigureAwait(false))
        {
            context.AddFailure("parent_id", "The selected parent would create a loop.");
        }
    }
}
