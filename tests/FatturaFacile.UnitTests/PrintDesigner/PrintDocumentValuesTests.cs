// <copyright file="PrintDocumentValuesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>The values of a stored document: the VAT breakdown, the address of the customer and the legal notices.</summary>
public sealed class PrintDocumentValuesTests
{
    [Fact]
    public void TheVatBreakdown_HasOneEntryPerRate_HighestRateFirst()
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        InvoiceItem[] rows = [Item(100m, 22m), Item(50m, 22m), Item(20m, 0m)];

        PrintVatBreakdown.Apply(values, rows, "N4");

        Assert.Equal("22 %\n0 %", values["Vat.Rate"]);
        Assert.Equal("22 %\n0 %", values["Vat.Description"]);
        Assert.Equal("150.00\n20.00", values["Vat.Taxable"]);
        Assert.Equal("33.00\n0.00", values["Vat.Tax"]);
        Assert.Equal("\nN4", values["Vat.Natura"]);
    }

    [Fact]
    public void TheVatBreakdown_OfADocumentWithoutLinesIsEmpty()
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);

        PrintVatBreakdown.Apply(values, [], nature: null);

        Assert.All(new[] { "Vat.Rate", "Vat.Taxable", "Vat.Tax", "Vat.Natura", "Vat.Description" }, key => Assert.Equal(string.Empty, values[key]));
        _ = Assert.Throws<ArgumentNullException>(() => PrintVatBreakdown.Apply(null!, [], null));
        _ = Assert.Throws<ArgumentNullException>(() => PrintVatBreakdown.Apply(values, null!, null));
    }

    [Fact]
    public void TheNatureOfAZeroRate_IsEmptyWhenTheInvoiceHasNone()
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);

        PrintVatBreakdown.Apply(values, [Item(20m, 0m)], nature: null);

        Assert.Equal(string.Empty, values["Vat.Natura"]);
    }

    [Fact]
    public void ThePrintedAddress_IsTheBillingOne_ThenTheDefault_ThenTheFirst()
    {
        var contact = Guid.NewGuid();
        var shipping = Address(contact, "Via Spedizione", ContactAddressTypes.Shipping, isDefault: true);
        var billing = Address(contact, "Via Fatture", ContactAddressTypes.Billing, isDefault: false);
        var other = Address(contact, "Via Altra", ContactAddressTypes.Other, isDefault: false);
        var shipping2 = Address(contact, "Via Magazzino", ContactAddressTypes.Shipping, isDefault: false);

        Assert.Same(billing, PrintContactAddresses.Pick([shipping, billing, other]));
        Assert.Same(shipping, PrintContactAddresses.Pick([other, shipping, shipping2]));
        Assert.Null(PrintContactAddresses.Pick([]));
        Assert.NotNull(PrintContactAddresses.Pick([other, shipping2]));
        _ = Assert.Throws<ArgumentNullException>(() => PrintContactAddresses.Pick(null!));
    }

    [Fact]
    public void TheCustomerValues_IncludeTheAddress()
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.SetLegalProfile(null, "Cantina Verdi", null, null);
        var address = new ContactAddress(Guid.NewGuid(), "Via Roma", "00100", "Roma", "IT");
        address.SetLocation("Via Roma", "12/B", "00100", "Roma", null, "IT");
        var values = new Dictionary<string, string>(StringComparer.Ordinal);

        PrintContactValues.Apply(values, contact, address);

        Assert.Equal("Cantina Verdi", values["Document.Customer.Name"]);
        Assert.Equal("Via Roma 12/B", values["Document.Customer.Address"]);
        Assert.Equal("00100", values["Document.Customer.Zip"]);
        Assert.Equal("Roma", values["Document.Customer.City"]);
        Assert.Equal("CH", values["Document.Customer.Country"]);
    }

    [Fact]
    public void ACustomerWithoutAddressOrContact_HasEmptyValues()
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);

        PrintContactValues.Apply(values, contact: null, address: null);

        Assert.All(new[] { "Document.Customer.Name", "Document.Customer.Address", "Document.Customer.Zip", "Document.Customer.City", "Document.Customer.Country" }, key => Assert.Equal(string.Empty, values[key]));
        _ = Assert.Throws<ArgumentNullException>(() => PrintContactValues.Apply(null!, null, null));
    }

    [Fact]
    public void TheLegalNotices_StayInItalian()
    {
        Assert.StartsWith("Scissione dei pagamenti", FatturaFacile.Domain.PrintDesigner.PrintLegalTexts.SplitPaymentNotice, StringComparison.Ordinal);
        Assert.StartsWith("Imposta di bollo", FatturaFacile.Domain.PrintDesigner.PrintLegalTexts.StampDutyNotice, StringComparison.Ordinal);
    }

    private static InvoiceItem Item(decimal total, decimal rate)
    {
        var item = new InvoiceItem(Guid.NewGuid(), "Line", 1m, total, rate);
        item.SetAmounts(0m, total);
        return item;
    }

    private static ContactAddress Address(Guid contact, string street, string type, bool isDefault)
    {
        var address = new ContactAddress(contact, street, "6900", "Lugano", "CH");
        address.SetType(type);
        address.SetDefault(isDefault);
        return address;
    }
}
