// <copyright file="ContactTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Domain.Crm;

public sealed class ContactTests
{
    [Fact]
    public void Constructor_SetsTheDefaults()
    {
        var contact = new Contact(ContactTypes.Customer, "CH");

        Assert.Equal(ContactTypes.Customer, contact.Type);
        Assert.Equal("CH", contact.Country);
        Assert.Equal(Contact.DefaultPaymentTermsDays, contact.PaymentTermsDays);
        Assert.Equal(Contact.UnknownEbillStatus, contact.EbillStatus);
        Assert.True(contact.EbillOptInPreferred);
        Assert.False(contact.IsPublicAdministration);
        Assert.Null(contact.TenantId);
    }

    [Theory]
    [InlineData("nope", "CH")]
    [InlineData(null, "CH")]
    [InlineData(ContactTypes.Client, "ch")]
    [InlineData(ContactTypes.Client, "CHE")]
    [InlineData(ContactTypes.Client, null)]
    public void Constructor_RejectsInvalidTypesAndCountries(string? type, string? country) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Contact(type!, country!));

    [Fact]
    public void ChangeTypeAndCountry_ValidateTheirValues()
    {
        var contact = new Contact(ContactTypes.Lead, "IT");

        contact.ChangeType(ContactTypes.Both);
        contact.ChangeCountry("DE");

        Assert.Equal(ContactTypes.Both, contact.Type);
        Assert.Equal("DE", contact.Country);
        Assert.Throws<ArgumentOutOfRangeException>(() => contact.ChangeType("x"));
        Assert.Throws<ArgumentOutOfRangeException>(() => contact.ChangeCountry("d"));
    }

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var contact = new Contact(ContactTypes.Lead, "IT");
        var tenant = Guid.NewGuid();

        contact.AssignTenant(tenant);

        Assert.Equal(tenant, contact.TenantId);
    }

    [Fact]
    public void SetLegalProfile_TrimsTheTextsAndRejectsBadValues()
    {
        var contact = new Contact(ContactTypes.Customer, "CH");

        contact.SetLegalProfile(LegalTypes.Person, "  Acme  ", " Ann ", "  ");

        Assert.Equal(LegalTypes.Person, contact.LegalType);
        Assert.Equal("Acme", contact.CompanyName);
        Assert.Equal("Ann", contact.FirstName);
        Assert.Null(contact.LastName);
        contact.SetLegalProfile(legalType: null, companyName: null, firstName: null, lastName: "Doe");
        Assert.Null(contact.LegalType);
        Assert.Equal("Doe", contact.LastName);
        Assert.Throws<ArgumentOutOfRangeException>(() => contact.SetLegalProfile("x", null, null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => contact.SetLegalProfile(null, new string('a', Contact.CompanyNameMaxLength + 1), null, null));
    }

    [Fact]
    public void DisplayName_PrefersTheCompanyThenTheFullName()
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        Assert.Equal(string.Empty, contact.DisplayName);

        contact.SetLegalProfile(null, null, "Ann", "Doe");
        Assert.Equal("Ann Doe", contact.DisplayName);

        contact.SetLegalProfile(null, "Acme", "Ann", "Doe");
        Assert.Equal("Acme", contact.DisplayName);
    }

    [Fact]
    public void SetChannels_TrimsAndClears()
    {
        var contact = new Contact(ContactTypes.Customer, "CH");

        contact.SetChannels(" a@b.ch ", " 123 ");
        Assert.Equal("a@b.ch", contact.Email);
        Assert.Equal("123", contact.Phone);

        contact.SetChannels(email: null, phone: " ");
        Assert.Null(contact.Email);
        Assert.Null(contact.Phone);
    }

    [Theory]
    [InlineData(" it 123.456-789 ", "IT123456789")]
    [InlineData("che-123.456.789", "CHE123456789")]
    [InlineData("   ", null)]
    [InlineData(null, null)]
    public void NormalizeIdentifier_RemovesNoiseAndUpperCases(string? raw, string? expected) =>
        Assert.Equal(expected, Contact.NormalizeIdentifier(raw));

    [Fact]
    public void SetFiscalIdentifiers_NormalizesEachValue()
    {
        var contact = new Contact(ContactTypes.Customer, "IT");

        contact.SetFiscalIdentifiers("it 1.2", "abc-def", "che 1", " eori 2 ");
        Assert.Equal("IT12", contact.VatNumber);
        Assert.Equal("ABCDEF", contact.FiscalCode);
        Assert.Equal("CHE1", contact.UidNumber);
        Assert.Equal("EORI2", contact.EoriNumber);

        contact.SetFiscalIdentifiers(null, " ", null, null);
        Assert.Null(contact.VatNumber);
        Assert.Null(contact.FiscalCode);
        Assert.Throws<ArgumentOutOfRangeException>(() => contact.SetFiscalIdentifiers(new string('1', Contact.IdentifierMaxLength + 1), null, null, null));
    }

    [Fact]
    public void SetInvoicingPublicSectorAndBanking_StoreTheirValues()
    {
        var contact = new Contact(ContactTypes.Customer, "IT");

        contact.SetInvoicing(" ABC1234 ", " pec@x.it ", " EXW ");
        contact.SetPublicSector(isPublicAdministration: true, isHealthcareEntity: true);
        contact.SetBanking(" CH93 ", " CH94 ");

        Assert.Equal("ABC1234", contact.SdiCode);
        Assert.Equal("pec@x.it", contact.Pec);
        Assert.Equal("EXW", contact.DefaultIncoterm);
        Assert.True(contact.IsPublicAdministration);
        Assert.True(contact.IsHealthcareEntity);
        Assert.Equal("CH93", contact.Iban);
        Assert.Equal("CH94", contact.QrIban);
        Assert.Throws<ArgumentOutOfRangeException>(() => contact.SetInvoicing("ABCDEFGH", null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => contact.SetBanking(new string('1', Contact.IbanMaxLength + 1), null));
    }

    [Fact]
    public void SetPaymentTermsDays_DefaultsToThirtyAndRejectsNegatives()
    {
        var contact = new Contact(ContactTypes.Customer, "IT");

        contact.SetPaymentTermsDays(0);
        Assert.Equal(0, contact.PaymentTermsDays);
        contact.SetPaymentTermsDays(null);
        Assert.Equal(Contact.DefaultPaymentTermsDays, contact.PaymentTermsDays);
        Assert.Throws<ArgumentOutOfRangeException>(() => contact.SetPaymentTermsDays(-1));
    }

    [Fact]
    public void SetDocumentLanguage_AcceptsSupportedLanguagesAndNull()
    {
        var contact = new Contact(ContactTypes.Customer, "IT");

        contact.SetDocumentLanguage("de");
        Assert.Equal("de", contact.DocumentLanguage);
        contact.SetDocumentLanguage(null);
        Assert.Null(contact.DocumentLanguage);
        Assert.Throws<ArgumentOutOfRangeException>(() => contact.SetDocumentLanguage("xx"));
    }

    [Fact]
    public void SetCommercialTermsAndEbill_StoreTheirValues()
    {
        var contact = new Contact(ContactTypes.Customer, "IT");
        var list = Guid.NewGuid();
        var term = Guid.NewGuid();

        contact.SetCommercialTerms(list, term);
        contact.SetEbillOptIn(optIn: false);

        Assert.Equal(list, contact.PriceListId);
        Assert.Equal(term, contact.PaymentTermId);
        Assert.False(contact.EbillOptInPreferred);
    }

    [Fact]
    public void SetParent_LinksAndRejectsSelf()
    {
        var contact = new Contact(ContactTypes.Customer, "IT");
        var parent = Guid.NewGuid();

        contact.SetParent(parent, " group ");
        Assert.Equal(parent, contact.ParentId);
        Assert.Equal("group", contact.HierarchyType);
        contact.SetParent(parentId: null, hierarchyType: null);
        Assert.Null(contact.ParentId);

        var error = Assert.Throws<BusinessRuleViolationException>(() => contact.SetParent(contact.Id, null));
        Assert.Equal(Contact.SelfParentCode, error.Code);
    }

    [Fact]
    public void SetRegistry_ValidatesTheClosedLists()
    {
        var contact = new Contact(ContactTypes.Customer, "IT");
        var at = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc);

        contact.SetRegistry("EuViesVat", " REA 1 ", 10.5m, "SRL", "Active", at);
        Assert.Equal("EuViesVat", contact.RegistrySource);
        Assert.Equal("REA 1", contact.ReaNumberProvince);
        Assert.Equal(10.5m, contact.ShareCapital);
        Assert.Equal("SRL", contact.LegalForm);
        Assert.Equal("Active", contact.VatActiveStatus);
        Assert.Equal(at, contact.RegistryLastVerifiedAt);

        contact.SetRegistry(null, null, null, null, null, null);
        Assert.Null(contact.RegistrySource);
        Assert.Null(contact.ShareCapital);
        Assert.Throws<ArgumentOutOfRangeException>(() => contact.SetRegistry("x", null, null, null, null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => contact.SetRegistry(null, null, null, "x", null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => contact.SetRegistry(null, null, null, null, "x", null));
        Assert.Throws<ArgumentOutOfRangeException>(() => contact.SetRegistry(null, null, -1m, null, null, null));
    }

    [Fact]
    public void MarkFiscalVerified_StampsTheVerification()
    {
        var contact = new Contact(ContactTypes.Customer, "IT");
        var at = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc);

        contact.MarkFiscalVerified(at, "format_check");

        Assert.Equal(at, contact.FiscalVerifiedAt);
        Assert.Equal("format_check", contact.FiscalVerificationSource);
        Assert.Throws<ArgumentException>(() => contact.MarkFiscalVerified(at, " "));
    }
}
