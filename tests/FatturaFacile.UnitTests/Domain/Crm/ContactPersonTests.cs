// <copyright file="ContactPersonTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.UnitTests.Domain.Crm;

public sealed class ContactPersonTests
{
    [Fact]
    public void Constructor_TrimsAndAppliesTheDefaults()
    {
        var contact = Guid.NewGuid();

        var person = new ContactPerson(contact, " Doe ");

        Assert.Equal(contact, person.ContactId);
        Assert.Equal("Doe", person.LastName);
        Assert.Equal(ContactPersonRoles.Other, person.Role);
        Assert.False(person.IsPrimary);
        Assert.Throws<ArgumentException>(() => new ContactPerson(contact, " "));
    }

    [Fact]
    public void SetIdentity_UpdatesTheNames()
    {
        var person = new ContactPerson(Guid.NewGuid(), "Doe");

        person.SetIdentity(" Ann ", " Roe ", " CFO ");

        Assert.Equal("Ann", person.FirstName);
        Assert.Equal("Roe", person.LastName);
        Assert.Equal("CFO", person.JobTitle);
        person.SetIdentity(null, "Roe", null);
        Assert.Null(person.FirstName);
        Assert.Throws<ArgumentException>(() => person.SetIdentity(null, " ", null));
    }

    [Fact]
    public void SetRole_DefaultsToOtherAndRejectsUnknownRoles()
    {
        var person = new ContactPerson(Guid.NewGuid(), "Doe");

        person.SetRole(ContactPersonRoles.Sales);
        Assert.Equal(ContactPersonRoles.Sales, person.Role);
        person.SetRole(null);
        Assert.Equal(ContactPersonRoles.Other, person.Role);
        Assert.Throws<ArgumentOutOfRangeException>(() => person.SetRole("boss"));
    }

    [Fact]
    public void ChannelsNotesPrimaryAndTenant_StoreTheirValues()
    {
        var person = new ContactPerson(Guid.NewGuid(), "Doe");
        var tenant = Guid.NewGuid();

        person.SetChannels(" a@b.ch ", " 1 ", " 2 ", " it ");
        person.SetNotes("  n  ");
        person.SetPrimary(isPrimary: true);
        person.AssignTenant(tenant);

        Assert.Equal("a@b.ch", person.Email);
        Assert.Equal("1", person.Phone);
        Assert.Equal("2", person.Mobile);
        Assert.Equal("it", person.Language);
        Assert.Equal("n", person.Notes);
        Assert.True(person.IsPrimary);
        Assert.Equal(tenant, person.TenantId);
        person.SetNotes(" ");
        Assert.Null(person.Notes);
        Assert.Throws<ArgumentOutOfRangeException>(() => person.SetChannels(null, null, null, "toolong"));
    }

    [Fact]
    public void RoleList_IsValidated()
    {
        Assert.True(ContactPersonRoles.IsValid("legal"));
        Assert.False(ContactPersonRoles.IsValid("x"));
        Assert.False(ContactPersonRoles.IsValid(null));
        Assert.Equal(7, ContactPersonRoles.All.Count);
    }
}
