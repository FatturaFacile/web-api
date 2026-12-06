// <copyright file="SaveContactCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.CrmFixtures;

namespace FatturaFacile.UnitTests.Application.Crm.Contacts;

public sealed class SaveContactCommandValidatorTests
{
    private readonly InMemoryRepository<Contact> _contacts = new();
    private readonly InMemoryRepository<PriceList> _priceLists = new();
    private readonly InMemoryRepository<PaymentTerm> _paymentTerms = new();
    private readonly SaveContactCommandValidator _validator;

    public SaveContactCommandValidatorTests()
    {
        _validator = new SaveContactCommandValidator(_contacts, _priceLists, _paymentTerms, new ContactLoopGuard(_contacts));
    }

    [Fact]
    public async Task Create_RequiresTypeAndCountry()
    {
        var result = await _validator.ValidateAsync(new SaveContactCommand());

        var names = result.Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        Assert.Contains("type", names);
        Assert.Contains("country", names);
    }

    [Fact]
    public async Task Update_WithoutFields_Passes() =>
        Assert.True((await _validator.ValidateAsync(new SaveContactCommand(Guid.NewGuid()))).IsValid);

    [Fact]
    public async Task ValidCreate_Passes()
    {
        var command = new SaveContactCommand
        {
            Type = Set<string?>(ContactTypes.Customer),
            Country = Set<string?>("CH"),
            LegalType = Set<string?>(LegalTypes.Company),
            CompanyName = Set<string?>("Acme"),
            Email = Set<string?>("a@b.ch"),
            DocumentLanguage = Set<string?>("it"),
            ShareCapital = Set<decimal?>(10m),
            PaymentTermsDays = Set<int?>(30),
            VatNumber = Set<string?>("CHE-116.281.710"),
            Address = Set<ContactAddressInput?>(new ContactAddressInput("Via", null, "6900", "Lugano", null, "CH")),
        };

        Assert.True((await _validator.ValidateAsync(command)).IsValid);
    }

    [Fact]
    public async Task LegalType_DrivesTheRequiredNames()
    {
        var company = await _validator.ValidateAsync(new SaveContactCommand(Guid.NewGuid()) { LegalType = Set<string?>(LegalTypes.Company) });
        var person = await _validator.ValidateAsync(new SaveContactCommand(Guid.NewGuid()) { LegalType = Set<string?>(LegalTypes.Person) });

        Assert.Equal(["company_name"], company.Errors.Select(e => e.PropertyName));
        Assert.Equal(["last_name"], person.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task InvalidScalars_AreReported()
    {
        var command = new SaveContactCommand(Guid.NewGuid())
        {
            Type = Set<string?>("nope"),
            Country = Set<string?>("CHE"),
            LegalType = Set<string?>("nope"),
            Email = Set<string?>("nope"),
            Pec = Set<string?>("nope"),
            DocumentLanguage = Set<string?>("xx"),
            RegistrySource = Set<string?>("xx"),
            LegalForm = Set<string?>("xx"),
            VatActiveStatus = Set<string?>("xx"),
            ShareCapital = Set<decimal?>(-1m),
            PaymentTermsDays = Set<int?>(-1),
            Phone = Set<string?>(new string('1', FatturaFacile.Domain.Crm.Contact.PhoneMaxLength + 1)),
            VatNumber = Set<string?>(new string('9', FatturaFacile.Domain.Crm.Contact.IdentifierMaxLength + 1)),
        };

        var result = await _validator.ValidateAsync(command);

        var names = result.Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        foreach (var field in new[] { "type", "country", "legal_type", "email", "pec", "document_language", "registry_source", "legal_form", "vat_active_status", "share_capital", "payment_terms_days", "phone", "vat_number" })
        {
            Assert.Contains(field, names);
        }
    }

    [Fact]
    public async Task ReferencedRows_MustExist()
    {
        var command = new SaveContactCommand(Guid.NewGuid())
        {
            PriceListId = Set<Guid?>(Guid.NewGuid()),
            PaymentTermId = Set<Guid?>(Guid.NewGuid()),
            ParentId = Set<Guid?>(Guid.NewGuid()),
        };

        var result = await _validator.ValidateAsync(command);

        Assert.Equal(["parent_id", "payment_term_id", "price_list_id"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task ReferencedRows_ThatExist_Pass()
    {
        var priceList = new PriceList("List", "CHF");
        var term = new PaymentTerm("30D", "30 days");
        var parent = Contact("Parent");
        _priceLists.Items.Add(priceList);
        _paymentTerms.Items.Add(term);
        _contacts.Items.Add(parent);
        var command = new SaveContactCommand(Guid.NewGuid())
        {
            PriceListId = Set<Guid?>(priceList.Id),
            PaymentTermId = Set<Guid?>(term.Id),
            ParentId = Set<Guid?>(parent.Id),
        };

        Assert.True((await _validator.ValidateAsync(command)).IsValid);
    }

    [Fact]
    public async Task Parent_ThatWouldCreateALoop_IsRejected()
    {
        var root = Contact("Root");
        var child = Contact("Child", parent: root.Id);
        _contacts.Items.Add(root);
        _contacts.Items.Add(child);

        var loop = await _validator.ValidateAsync(new SaveContactCommand(root.Id) { ParentId = Set<Guid?>(child.Id) });
        var clearing = await _validator.ValidateAsync(new SaveContactCommand(root.Id) { ParentId = Set<Guid?>(null) });
        var creating = await _validator.ValidateAsync(new SaveContactCommand { Type = Set<string?>(ContactTypes.Customer), Country = Set<string?>("CH"), ParentId = Set<Guid?>(root.Id) });

        Assert.Contains(loop.Errors, e => string.Equals(e.ErrorMessage, "The selected parent would create a loop.", StringComparison.Ordinal));
        Assert.True(clearing.IsValid);
        Assert.True(creating.IsValid);
    }

    [Fact]
    public async Task Address_IsCheckedOnlyWhenSupplied()
    {
        var empty = await _validator.ValidateAsync(new SaveContactCommand(Guid.NewGuid()) { Address = Set<ContactAddressInput?>(new ContactAddressInput(null, null, null, null, null, null)) });
        var absent = await _validator.ValidateAsync(new SaveContactCommand(Guid.NewGuid()) { Address = Set<ContactAddressInput?>(null) });
        var missing = await _validator.ValidateAsync(new SaveContactCommand(Guid.NewGuid()) { Address = Set<ContactAddressInput?>(new ContactAddressInput("Via", null, null, " ", null, null)) });
        var tooLong = await _validator.ValidateAsync(new SaveContactCommand(Guid.NewGuid())
        {
            Address = Set<ContactAddressInput?>(new ContactAddressInput(new string('s', ContactAddress.TextMaxLength + 1), null, new string('1', ContactAddress.CodeMaxLength + 1), "City", null, "CHE")),
        });

        Assert.True(empty.IsValid);
        Assert.True(absent.IsValid);
        Assert.Equal(["address.city", "address.country", "address.postal_code"], missing.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal(["address.country", "address.postal_code", "address.street"], tooLong.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(tooLong.Errors, e => string.Equals(e.ErrorMessage, "The address.country field must be 2 characters.", StringComparison.Ordinal));
        Assert.Contains(missing.Errors, e => string.Equals(e.ErrorMessage, "The address.country field is required when address is present.", StringComparison.Ordinal));
    }
}
