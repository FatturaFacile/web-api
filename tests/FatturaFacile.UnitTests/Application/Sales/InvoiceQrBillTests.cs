// <copyright file="InvoiceQrBillTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.Sales.QrBills;
using FatturaFacile.Application.SwissFiscal;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using IQrCodeEncoder = FatturaFacile.Application.Common.Interfaces.IQrCodeEncoder;

namespace FatturaFacile.UnitTests.Application.Sales;

/// <summary>
/// The account, reference, address and image rules of the QR-bill of an invoice.
/// </summary>
public sealed class InvoiceQrBillTests
{
    private const string QrIban = "CH4431999123000889012";
    private const string Iban = "CH9300762011623852957";

    private readonly InMemoryRepository<Tenant> _tenants = new();
    private readonly InMemoryRepository<Contact> _contacts = new();
    private readonly InMemoryRepository<ContactAddress> _addresses = new();
    private readonly Mock<IQrCodeEncoder> _encoder = new();
    private readonly Mock<ITranslator> _translator = new();

    public InvoiceQrBillTests()
    {
        _encoder.Setup(e => e.Encode(It.IsAny<string>())).Returns(new QrCodeMatrix(25));
    }

    [Fact]
    public async Task Build_DerivesAQrReferenceAndRemembersIt()
    {
        var (invoice, factory) = Arrange(QrIban, iban: null);

        var bill = await factory.BuildAsync(invoice, CancellationToken.None);

        Assert.Equal("QRR", bill.Request.ReferenceType);
        Assert.Equal(bill.Request.Reference, invoice.QrReference);
        Assert.Equal(122m, bill.Request.Amount);
        Assert.Equal("Invoice INV-2026-0001", bill.Request.UnstructuredMessage);
        Assert.Null(bill.Request.Debtor);
        Assert.StartsWith("SPC\n0200\n1\n" + QrIban, bill.Payload, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Build_PrefersACreditorReferenceOnTheRegularAccount()
    {
        var (invoice, factory) = Arrange(QrIban, Iban, "SCOR");

        var bill = await factory.BuildAsync(invoice, CancellationToken.None);

        Assert.Equal("SCOR", bill.Request.ReferenceType);
        Assert.Equal(Iban, bill.Request.Account);
        Assert.StartsWith("RF", invoice.QrReference, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Build_WithoutAReference_RemembersNothing()
    {
        var (invoice, factory) = Arrange(qrIban: null, Iban);

        var bill = await factory.BuildAsync(invoice, CancellationToken.None);

        Assert.Equal("NON", bill.Request.ReferenceType);
        Assert.Null(invoice.QrReference);
    }

    [Fact]
    public async Task Build_UsesTheTranslatedMessageAndTheBillingAddress()
    {
        var (invoice, factory) = Arrange(QrIban, iban: null);
        _translator
            .Setup(t => t.TranslateAsync("qr_bill.additional_message", null, It.IsAny<IReadOnlyDictionary<string, object?>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("Rechnung INV-2026-0001");
        var shipping = new ContactAddress(invoice.ContactId, "Hafen 1", "4000", "Basel", "CH");
        shipping.SetType(ContactAddressTypes.Shipping);
        _addresses.Items.Add(shipping);
        _addresses.Items.Add(new ContactAddress(invoice.ContactId, "Rechnungsweg 2", "3000", "Bern", "CH"));

        var bill = await factory.BuildAsync(invoice, CancellationToken.None);

        Assert.Equal("Rechnung INV-2026-0001", bill.Request.UnstructuredMessage);
        Assert.Equal("Rechnungsweg 2", bill.Request.Debtor!.Street);
    }

    [Theory]
    [InlineData(null, null, "USD", InvoiceQrBillErrors.InvalidCurrency)]
    [InlineData(null, null, "CHF", InvoiceQrBillErrors.MissingCreditorIban)]
    [InlineData(null, "DE89370400440532013000", "CHF", InvoiceQrBillErrors.InvalidCreditorIban)]
    public async Task Build_RefusesCurrenciesAndAccounts(string? qrIban, string? iban, string currency, string code)
    {
        var (invoice, factory) = Arrange(qrIban, iban, currency: currency);

        var failure = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => factory.BuildAsync(invoice, CancellationToken.None));

        Assert.Equal(code, failure.Code);
    }

    [Fact]
    public async Task Build_RefusesAPaidInvoiceAndAnIncompleteCreditor()
    {
        var (paid, factory) = Arrange(QrIban, iban: null);
        paid.ApplyCollected(122m);
        var (incomplete, withoutAddress) = Arrange(QrIban, iban: null, address: false);

        var amount = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => factory.BuildAsync(paid, CancellationToken.None));
        var creditor = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => withoutAddress.BuildAsync(incomplete, CancellationToken.None));

        Assert.Equal(InvoiceQrBillErrors.InvalidAmount, amount.Code);
        Assert.Equal(InvoiceQrBillErrors.MissingCreditorAddress, creditor.Code);
    }

    [Theory]
    [InlineData("000000000000000000000000001", QrIban, InvoiceQrBillErrors.InvalidReference)]
    [InlineData("ABC", QrIban, InvoiceQrBillErrors.InvalidReference)]
    [InlineData("RF18539007547034", QrIban, InvoiceQrBillErrors.ReferenceMismatch)]
    [InlineData("210000000003139471430009017", Iban, InvoiceQrBillErrors.ReferenceMismatch)]
    [InlineData("RF00539007547034", Iban, InvoiceQrBillErrors.ValidationFailed)]
    public async Task Build_ChecksAStoredReference(string reference, string account, string code)
    {
        var (invoice, factory) = string.Equals(account, QrIban, StringComparison.Ordinal)
            ? Arrange(account, iban: null)
            : Arrange(qrIban: null, account);
        invoice.RememberQrReference(reference);

        var failure = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => factory.BuildAsync(invoice, CancellationToken.None));

        Assert.Equal(code, failure.Code);
    }

    [Theory]
    [InlineData("210000000003139471430009017", "QRR")]
    [InlineData("RF18539007547034", "SCOR")]
    public async Task Build_KeepsAValidStoredReference(string reference, string type)
    {
        var (invoice, factory) = Arrange(QrIban, Iban);
        invoice.RememberQrReference(reference);

        var bill = await factory.BuildAsync(invoice, CancellationToken.None);

        Assert.Equal(type, bill.Request.ReferenceType);
        Assert.Equal(reference, bill.Request.Reference);
    }

    [Fact]
    public void Address_ReadsTwoCombinedLines()
    {
        var tenant = Company(new() { ["address_line_1"] = "Seestrasse 12a", ["address_line_2"] = "8002 Zurich", ["country"] = "li" });

        var address = SwissCreditorAddresses.From(tenant);

        Assert.Equal(("Seestrasse", "12a", "8002", "Zurich", "LI"), (address!.Street, address.HouseNumber, address.PostalCode, address.Town, address.Country));
        Assert.Null(SwissCreditorAddresses.From(Company(new() { ["address_line_1"] = "Seestrasse" })));
    }

    [Theory]
    [InlineData("  Café—Bar “x”…\t", "Café-Bar \"x\"...")]
    [InlineData("Ẁide中", "Wide")]
    [InlineData(null, "")]
    public void Text_IsNormalizedToTheCharacterSet(string? value, string expected) => Assert.Equal(expected, SwissQrText.Clean(value, 70));

    [Fact]
    public void Text_IsCutToTheFieldLength() => Assert.Equal("abc", SwissQrText.Clean("abc def", 4));

    [Fact]
    public void Png_IsASquareImageOfTheModules()
    {
        var image = QrBillPng.Render(new QrCodeMatrix(25));

        Assert.Equal<byte>([0x89, 0x50, 0x4E, 0x47], image[..4]);
        Assert.Equal(525, (image[18] << 8) | image[19]);
        Assert.StartsWith("data:image/png;base64,", QrBillPng.Base64Image(new QrCodeMatrix(21)), StringComparison.Ordinal);
        Assert.Throws<ArgumentException>(() => QrBillPng.Render(new QrCodeMatrix(0)));
    }

    private static Tenant Company(Dictionary<string, string> fields)
    {
        var tenant = new Tenant("Acme", "Acme SA", "CH", "CHF");
        if (fields.Count > 0)
        {
            _ = tenant.UpdatePreferences("company", fields.ToDictionary(f => f.Key, f => JsonSerializer.SerializeToElement(f.Value), StringComparer.Ordinal));
        }

        return tenant;
    }

    private (Invoice Invoice, InvoiceQrBillFactory Factory) Arrange(
        string? qrIban,
        string? iban,
        string referenceType = "QRR",
        string currency = "CHF",
        bool address = true)
    {
        var tenant = Company(address ? new() { ["street"] = "Bahnweg", ["postal_code"] = "8000", ["city"] = "Zurich" } : []);
        tenant.ChangeQrIban(qrIban);
        tenant.ChangeIban(iban);
        tenant.ChangeDefaultReferenceType(referenceType);
        _tenants.Items.Add(tenant);
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.SetLegalProfile(LegalTypes.Company, "Kunde AG", null, null);
        _contacts.Items.Add(contact);
        var invoice = new Invoice(contact.Id, "INV-2026-0001", InvoiceTypes.Standard, new DateOnly(2026, 3, 1), currency);
        invoice.AssignTenant(tenant.Id);
        invoice.SetTotals(100m, 0m, 100m, 22m, 122m);
        return (invoice, new InvoiceQrBillFactory(_tenants, _contacts, _addresses, _encoder.Object, _translator.Object));
    }
}
