// <copyright file="SwissEbillFlow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissEbill.Customers;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Application.SwissEbill.Payload;
using FatturaFacile.Application.SwissEbill.Transmissions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SwissEbill;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// A company, an enrolled customer and an issued invoice that can be sent through eBill, with the real services over
/// in-memory repositories.
/// </summary>
public sealed class SwissEbillFlow
{
    public const string BillerId = "41000000000000004";
    public const string Recipient = "41370434311038803";

    public SwissEbillFlow()
    {
        Tenant = new Tenant("Flow", "Flow AG", "CH", "CHF");
        Tenant.SetFiscalIdentifiers(fiscalCode: null, vatNumber: null, "CHE-109.322.551");
        Tenant.ChangeIban("CH9300762011623852957");
        var company = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
            """{"street":"Bahnhofstrasse","house_number":"1","postal_code":"8001","city":"Zurich","country":"CH"}""")!;
        _ = Tenant.UpdatePreferences("company", company);
        Tenants.Items.Add(Tenant);

        Contact = new Contact(ContactTypes.Customer, "CH");
        Contact.SetLegalProfile(legalType: null, "Debtor AG", firstName: null, lastName: null);
        Contact.SetFiscalIdentifiers(vatNumber: null, fiscalCode: null, "CHE-109.322.551", eoriNumber: null);
        Contact.RecordEbillDirectory(Recipient, EbillParticipantStatuses.Enrolled, EbillChannelTypes.B2bEnterprise, Eb.Now);
        Contacts.Items.Add(Contact);
        Addresses.Items.Add(new ContactAddress(Contact.Id, "Seestrasse", "8002", "Zurich", "CH"));

        Invoice = AddInvoice("INV-2026-0001");

        Setting = Eb.AddSetting(enabled: true);
        Setting.SetIssuer(issuerName: null, BillerId);

        _ = User.Setup(u => u.UserId).Returns(UserId);
        _ = Eb.Gateway
            .Setup(g => g.SubmitAsync(It.IsAny<EbillGatewayTarget>(), It.IsAny<EbillSubmission>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new EbillReceipt(string.Create(CultureInfo.InvariantCulture, $"TX-{Transmissions.Items.Count}"), Eb.Now));
    }

    public SwissEbillHarness Eb { get; } = new();

    public Guid UserId { get; } = Guid.CreateVersion7();

    public Tenant Tenant { get; }

    public Contact Contact { get; }

    public Invoice Invoice { get; }

    public EbillSetting Setting { get; }

    public InMemoryRepository<Tenant> Tenants { get; } = new();

    public InMemoryRepository<Contact> Contacts { get; } = new();

    public InMemoryRepository<ContactAddress> Addresses { get; } = new();

    public InMemoryRepository<Invoice> Invoices { get; } = new();

    public InMemoryRepository<InvoiceItem> Items { get; } = new();

    public InMemoryRepository<EbillTransmissionEvent> Events { get; } = new();

    public InMemoryRepository<EbillWebhookEvent> Ledger { get; } = new();

    public Mock<ICurrentUserService> User { get; } = new();

    public Mock<IEbillCourtesyPdfRenderer> Pdfs { get; } = new();

    public InMemoryRepository<EbillTransmission> Transmissions => Eb.Transmissions;

    public EbillInvoiceLoader Loader => new(Invoices, Items, Tenants, Contacts, Addresses);

    public EbillPayloadBuilder Builder => new(Pdfs.Object, Eb.Clock.Object, Options.Create(Eb.Options));

    public EbillTransmissionStore Store => new(Transmissions);

    public EbillTransmissionLifecycle Lifecycle => new(Transmissions, Events, Invoices, User.Object, Eb.Clock.Object);

    public EbillDelivery Delivery => new(Eb.Store, Eb.Resolver.Object, Eb.Secrets.Object, Invoices, Lifecycle, Eb.UnitOfWork.Object);

    public EbillTransmitter Transmitter => new(Eb.Store, Loader, Builder, Store, Lifecycle, Delivery, Eb.UnitOfWork.Object);

    public EbillCustomerDirectory Customers => new(Eb.Directory, Contacts, Eb.Clock.Object, Eb.UnitOfWork.Object);

    public Invoice AddInvoice(string number)
    {
        var invoice = new Invoice(Contact.Id, number, InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "CHF");
        invoice.SetDueDate(new DateOnly(2026, 3, 31));
        invoice.SetTotals(100m, 0m, 100m, 8.1m, 108.1m);
        invoice.Approve();
        invoice.Issue(Eb.Now, by: null);
        invoice.AssignTenant(Tenant.Id);
        Invoices.Items.Add(invoice);
        var item = new InvoiceItem(invoice.Id, "Widget <&>" + (char)1, 2m, 50m, 8.1m);
        item.SetAmounts(0m, 100m);
        Items.Items.Add(item);
        return invoice;
    }

    public EbillTransmission AddTransmission(string status, string? transaction = "TX-1", Guid? invoiceId = null)
    {
        var transmission = new EbillTransmission(invoiceId ?? Invoice.Id, Setting.Id, "key-" + Guid.NewGuid().ToString("N"), BillerId, Recipient, 108.1m, "CHF");
        transmission.Address(Contact.Id, EbillChannelTypes.B2bEnterprise, supersedesId: null);
        transmission.AttachPayload(EbillDocumentVersions.SixEbillXml, "<x/>", "hash", pdfSha256: null, pdfSizeBytes: null);
        if (transaction is not null)
        {
            transmission.RecordReceipt(transaction, Eb.Now);
        }

        string[] path = status switch
        {
            EbillTransmissionStatuses.Draft => [],
            EbillTransmissionStatuses.Queued => [EbillTransmissionStatuses.Queued],
            EbillTransmissionStatuses.Transmitted => [EbillTransmissionStatuses.Queued, EbillTransmissionStatuses.Transmitted],
            EbillTransmissionStatuses.FailedTechnical => [EbillTransmissionStatuses.FailedTechnical],
            EbillTransmissionStatuses.Cancelled => [EbillTransmissionStatuses.Cancelled],
            _ => [EbillTransmissionStatuses.Queued, EbillTransmissionStatuses.Transmitted, status],
        };
        foreach (var step in path)
        {
            _ = transmission.TransitionTo(step, EbillEventSources.System, Eb.Now);
        }

        Transmissions.Items.Add(transmission);
        return transmission;
    }
}
