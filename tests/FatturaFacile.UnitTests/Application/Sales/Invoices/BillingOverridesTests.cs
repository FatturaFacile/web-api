// <copyright file="BillingOverridesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class BillingOverridesTests
{
    private static readonly DateOnly Day = new(2026, 6, 15);

    [Fact]
    public void None_IsSharedAndStatesNothing()
    {
        Assert.Same(BillingOverrides.None, BillingOverrides.None);
        Assert.False(BillingOverrides.None.Date.HasValue);
        Assert.False(BillingOverrides.None.Notes.HasValue);
    }

    [Fact]
    public void Apply_WithoutOverridesUsesTheDefaults()
    {
        var invoice = Create();

        BillingOverrides.None.Apply(invoice, Day.AddDays(30), "Generated from order");

        Assert.Equal((Day.AddDays(30), "Generated from order"), (invoice.DueDate, invoice.Notes));
        Assert.Equal((SalesOrderInvoicer.DefaultPaymentMethod, SalesOrderInvoicer.DefaultPaymentTerms), (invoice.PaymentMethod, invoice.PaymentTerms));
        Assert.Null(invoice.PaymentTermId);
        Assert.Null(invoice.BankName);
        Assert.Null(invoice.BankIban);
    }

    [Fact]
    public void Apply_TakesWhatTheCallerStated()
    {
        var invoice = Create();
        var overrides = new BillingOverrides
        {
            Notes = new Optional<string?>("Custom notes"),
            PaymentMethod = new Optional<string?>("MP01"),
            PaymentTerms = new Optional<string?>("TP01"),
            BankName = new Optional<string?>("Bank"),
            BankIban = new Optional<string?>("CH9300762011623852957"),
        };

        overrides.Apply(invoice, Day.AddDays(10), "Generated from order");

        Assert.Equal((Day.AddDays(10), "Custom notes", "MP01", "TP01"), (invoice.DueDate, invoice.Notes, invoice.PaymentMethod, invoice.PaymentTerms));
        Assert.Equal(("Bank", "CH9300762011623852957"), (invoice.BankName, invoice.BankIban));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Apply_BlankNotesFallBackToTheDefault(string? notes)
    {
        var invoice = Create();

        new BillingOverrides { Notes = new Optional<string?>(notes) }.Apply(invoice, Day, "Default");

        Assert.Equal("Default", invoice.Notes);
    }

    [Fact]
    public void Apply_WithoutDefaultNotesTheInvoiceHasNone()
    {
        var invoice = Create();

        BillingOverrides.None.Apply(invoice, Day, defaultNotes: null);

        Assert.Null(invoice.Notes);
    }

    [Fact]
    public void Apply_NullInvoice_Throws() =>
        Assert.Throws<ArgumentNullException>(() => BillingOverrides.None.Apply(null!, Day, null));

    private static Invoice Create() => new(Guid.NewGuid(), "INV-1", InvoiceTypes.Standard, Day, "EUR");
}
