// <copyright file="ContactValueListsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.UnitTests.Domain.Crm;

public sealed class ContactValueListsTests
{
    [Theory]
    [InlineData("client", true)]
    [InlineData("customer", true)]
    [InlineData("supplier", true)]
    [InlineData("both", true)]
    [InlineData("lead", true)]
    [InlineData("Client", false)]
    [InlineData(null, false)]
    public void ContactTypes_IsValid_IsCaseSensitive(string? type, bool expected) =>
        Assert.Equal(expected, ContactTypes.IsValid(type));

    [Fact]
    public void ContactTypes_Groups_AreStable()
    {
        Assert.Equal(5, ContactTypes.All.Count);
        Assert.Equal(["customer", "client", "both"], ContactTypes.ClientSide);
        Assert.Equal(["supplier", "both"], ContactTypes.SupplierSide);
    }

    [Theory]
    [InlineData("company", true)]
    [InlineData("person", true)]
    [InlineData("x", false)]
    [InlineData(null, false)]
    public void LegalTypes_IsValid(string? value, bool expected) =>
        Assert.Equal(expected, LegalTypes.IsValid(value));

    [Fact]
    public void RegistryValues_Contains_ChecksTheList()
    {
        Assert.True(ContactRegistryValues.Contains(ContactRegistryValues.Sources, "EuViesVat"));
        Assert.False(ContactRegistryValues.Contains(ContactRegistryValues.Sources, "x"));
        Assert.False(ContactRegistryValues.Contains(ContactRegistryValues.Sources, null));
        Assert.Throws<ArgumentNullException>(() => ContactRegistryValues.Contains(null!, "x"));
        Assert.Equal(4, ContactRegistryValues.DocumentLanguages.Count);
        Assert.Equal(6, ContactRegistryValues.LegalForms.Count);
        Assert.Equal(5, ContactRegistryValues.VatActiveStatuses.Count);
    }
}
