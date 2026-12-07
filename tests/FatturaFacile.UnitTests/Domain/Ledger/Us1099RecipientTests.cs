// <copyright file="Us1099RecipientTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class Us1099RecipientTests
{
    [Fact]
    public void Constructor_AppliesTheDefaults()
    {
        var recipient = new Us1099Recipient(" Acme ");

        Assert.Equal(("Acme", "ein", "1099-NEC", false), (recipient.Name, recipient.TinType, recipient.DefaultForm, recipient.IsExempt));
        Assert.Null(recipient.Tin);
        Assert.Null(recipient.ContactId);
        Assert.Null(recipient.W9ReceivedOn);
    }

    [Fact]
    public void Constructor_RejectsABlankName() =>
        Assert.Throws<ArgumentException>(() => new Us1099Recipient(" "));

    [Fact]
    public void Revise_ReplacesTheAttributes()
    {
        var recipient = new Us1099Recipient("Acme");

        recipient.Revise(" Beta ", " Beta LLC ", "ssn", "1099-MISC", isExempt: true, new DateOnly(2026, 1, 5));

        Assert.Equal(("Beta", "Beta LLC", "ssn", "1099-MISC", true, new DateOnly(2026, 1, 5)), (recipient.Name, recipient.BusinessName, recipient.TinType, recipient.DefaultForm, recipient.IsExempt, recipient.W9ReceivedOn));
    }

    [Fact]
    public void Revise_RejectsAnUnknownTinType()
    {
        var recipient = new Us1099Recipient("Acme");

        Assert.Throws<ArgumentException>(() => recipient.Revise("Acme", null, "itin", "1099-NEC", isExempt: false, null));
    }

    [Fact]
    public void Revise_RejectsAnUnknownForm()
    {
        var recipient = new Us1099Recipient("Acme");

        Assert.Throws<ArgumentException>(() => recipient.Revise("Acme", null, "ein", "1099-K", isExempt: false, null));
    }

    [Fact]
    public void Relocate_KeepsTheAddressAndUpperCasesTheState()
    {
        var recipient = new Us1099Recipient("Acme");

        recipient.Relocate(" 1 Main St ", "Austin", "tx", "78701");

        Assert.Equal(("1 Main St", "Austin", "TX", "78701"), (recipient.AddressLine, recipient.City, recipient.State, recipient.Zip));
    }

    [Fact]
    public void Relocate_ClearsTheAddressWithNulls()
    {
        var recipient = new Us1099Recipient("Acme");
        recipient.Relocate("1 Main St", "Austin", "TX", "78701");

        recipient.Relocate(null, null, null, null);

        Assert.Equal((null, null, null, null), (recipient.AddressLine, recipient.City, recipient.State, recipient.Zip));
    }

    [Fact]
    public void Relocate_RejectsABadState()
    {
        var recipient = new Us1099Recipient("Acme");

        Assert.Throws<ArgumentException>(() => recipient.Relocate(null, null, "T", null));
    }

    [Fact]
    public void SetTin_StoresTheProtectedNumberAndItsLastFourDigits()
    {
        var recipient = new Us1099Recipient("Acme");

        recipient.SetTin("12-3456789", text => "enc(" + text + ")");

        Assert.Equal(("enc(12-3456789)", "6789"), (recipient.Tin, recipient.TinLast4));
    }

    [Fact]
    public void SetTin_WithNullForgetsTheNumber()
    {
        var recipient = new Us1099Recipient("Acme");
        recipient.SetTin("12-3456789", text => text);

        recipient.SetTin(null, text => text);

        Assert.Equal((null, null), (recipient.Tin, recipient.TinLast4));
    }

    [Fact]
    public void SetTin_RejectsAMalformedNumberAndAMissingProtector()
    {
        var recipient = new Us1099Recipient("Acme");

        Assert.Throws<ArgumentException>(() => recipient.SetTin("123", text => text));
        Assert.Throws<ArgumentNullException>(() => recipient.SetTin("12-3456789", null!));
    }

    [Fact]
    public void LinkContact_KeepsTheContact()
    {
        var recipient = new Us1099Recipient("Acme");
        var contact = Guid.NewGuid();

        recipient.LinkContact(contact);

        Assert.Equal(contact, recipient.ContactId);
    }

    [Fact]
    public void AssignTenant_KeepsTheTenant()
    {
        var recipient = new Us1099Recipient("Acme");
        var tenant = Guid.NewGuid();

        recipient.AssignTenant(tenant);

        Assert.Equal(tenant, recipient.TenantId);
    }
}
