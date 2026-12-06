// <copyright file="ContactAddressTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.UnitTests.Domain.Crm;

public sealed class ContactAddressTests
{
    [Fact]
    public void Constructor_TrimsAndAppliesTheDefaults()
    {
        var contact = Guid.NewGuid();

        var address = new ContactAddress(contact, " Main St ", " 8000 ", " Zurich ", "CH");

        Assert.Equal(contact, address.ContactId);
        Assert.Equal("Main St", address.Street);
        Assert.Equal("8000", address.PostalCode);
        Assert.Equal("Zurich", address.City);
        Assert.Equal("CH", address.Country);
        Assert.Equal(ContactAddressTypes.Billing, address.Type);
        Assert.False(address.IsDefault);
    }

    [Theory]
    [InlineData(" ", "1", "c", "CH")]
    [InlineData("s", " ", "c", "CH")]
    [InlineData("s", "1", " ", "CH")]
    public void Constructor_RequiresTheMandatoryTexts(string street, string postal, string city, string country) =>
        Assert.Throws<ArgumentException>(() => new ContactAddress(Guid.NewGuid(), street, postal, city, country));

    [Theory]
    [InlineData("ch")]
    [InlineData("CHE")]
    [InlineData(null)]
    public void Constructor_RejectsInvalidCountries(string? country) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ContactAddress(Guid.NewGuid(), "s", "1", "c", country!));

    [Fact]
    public void SetLocation_ReplacesTheLocation()
    {
        var address = new ContactAddress(Guid.NewGuid(), "s", "1", "c", "CH");

        address.SetLocation("Road", " 5 ", "9000", "Bern", " BE ", "IT");

        Assert.Equal("Road", address.Street);
        Assert.Equal("5", address.HouseNumber);
        Assert.Equal("9000", address.PostalCode);
        Assert.Equal("Bern", address.City);
        Assert.Equal("BE", address.StateCanton);
        Assert.Equal("IT", address.Country);
        Assert.Throws<ArgumentOutOfRangeException>(() => address.SetLocation("Road", null, "9000", "Bern", null, "it"));
    }

    [Fact]
    public void SetType_DefaultsToBillingAndRejectsUnknownTypes()
    {
        var address = new ContactAddress(Guid.NewGuid(), "s", "1", "c", "CH");

        address.SetType(ContactAddressTypes.Shipping);
        Assert.Equal(ContactAddressTypes.Shipping, address.Type);
        address.SetType(null);
        Assert.Equal(ContactAddressTypes.Billing, address.Type);
        Assert.Throws<ArgumentOutOfRangeException>(() => address.SetType("x"));
    }

    [Fact]
    public void SetDescriptionDefaultAndTenant_StoreTheirValues()
    {
        var address = new ContactAddress(Guid.NewGuid(), "s", "1", "c", "CH");
        var tenant = Guid.NewGuid();

        address.SetDescription(" Home ", " Ann ", "  notes  ");
        address.SetDefault(isDefault: true);
        address.AssignTenant(tenant);

        Assert.Equal("Home", address.Label);
        Assert.Equal("Ann", address.RecipientName);
        Assert.Equal("notes", address.Notes);
        Assert.True(address.IsDefault);
        Assert.Equal(tenant, address.TenantId);
        address.SetDescription(null, null, " ");
        Assert.Null(address.Label);
        Assert.Null(address.Notes);
    }

    [Fact]
    public void AddressTypes_AreValidated()
    {
        Assert.True(ContactAddressTypes.IsValid("other"));
        Assert.False(ContactAddressTypes.IsValid("x"));
        Assert.False(ContactAddressTypes.IsValid(null));
        Assert.Equal(4, ContactAddressTypes.All.Count);
    }
}
