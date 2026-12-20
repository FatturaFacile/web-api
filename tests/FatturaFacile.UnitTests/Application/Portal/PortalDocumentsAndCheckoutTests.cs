// <copyright file="PortalDocumentsAndCheckoutTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.Portal.Checkout;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Application.Portal.Documents;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Portal;

public sealed class PortalDocumentsAndCheckoutTests
{
    [Fact]
    public async Task DeliveryNotes_ListAndPdf_RespectContactOwnership()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var other = harness.SeedContact(tenant.Id, "Other");
        var (sessionToken, _) = harness.SeedToken(contact, PortalAccessToken.SessionTokenType);

        var ownNote = new DeliveryNote(contact.Id, "DDT-001", new DateOnly(2026, 12, 10));
        ownNote.AssignTenant(tenant.Id);
        ownNote.SetCarrier("DHL", null, null, "TRACK123");
        harness.DeliveryNotes.Items.Add(ownNote);

        var foreignNote = new DeliveryNote(other.Id, "DDT-002", new DateOnly(2026, 12, 10));
        foreignNote.AssignTenant(tenant.Id);
        harness.DeliveryNotes.Items.Add(foreignNote);

        var listHandler = new ListPortalDeliveryNotesQueryHandler(harness.TokenService, harness.DeliveryNotes, harness.GridQuery);
        var result = await listHandler.Handle(new ListPortalDeliveryNotesQuery(sessionToken, GridRequest.Default), CancellationToken.None);

        Assert.NotNull(result.Page);
        var dto = Assert.Single(result.Page.Items);
        Assert.Equal("DDT-001", dto.DdtNumber);
        Assert.Contains("dhl.com", dto.Shipment.TrackingUrl, StringComparison.Ordinal);

        var loader = new PrintTemplateLoader(
            harness.PrintTemplates,
            new InMemoryRepository<ProtectedRegulatoryZone>(),
            new InMemoryRepository<PrintDocumentTemplateVersion>());
        var dataResolver = new PrintDataResolver(
            [new DeliveryNotePrintDocumentData(harness.DeliveryNotes, harness.DeliveryNoteItems, harness.Contacts, harness.ContactAddresses)],
            new Mock<ITranslator>().Object,
            new Mock<IPrintCompanyReader>().Object);
        var renderEngine = new PrintRenderEngine([new PrintPdfRenderer(new BarcodeService(new Mock<FatturaFacile.Application.Common.Interfaces.IQrCodeEncoder>().Object))]);
        var pdfRenderer = new PortalDeliveryNotePdfRenderer(harness.PrintTemplates, loader, dataResolver, renderEngine);
        var pdfHandler = new DownloadPortalDeliveryNotePdfQueryHandler(harness.TokenService, harness.DeliveryNotes, pdfRenderer);

        var pdf = await pdfHandler.Handle(new DownloadPortalDeliveryNotePdfQuery(sessionToken, ownNote.Id), CancellationToken.None);
        Assert.Equal("application/pdf", pdf.ContentType);
        Assert.True(pdf.Content.Length > 0);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => pdfHandler.Handle(new DownloadPortalDeliveryNotePdfQuery(sessionToken, foreignNote.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Invoices_ListAndShow_ExcludeProformaAndFilterByPaymentStatus()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var other = harness.SeedContact(tenant.Id, "Other");
        var (sessionToken, _) = harness.SeedToken(contact, PortalAccessToken.SessionTokenType);

        var inv = new Invoice(contact.Id, "INV-1", InvoiceTypes.Standard, new DateOnly(2026, 12, 1), "EUR");
        inv.AssignTenant(tenant.Id);
        var proforma = new Invoice(contact.Id, "PRO-1", InvoiceTypes.Proforma, new DateOnly(2026, 12, 1), "EUR");
        proforma.AssignTenant(tenant.Id);
        var foreignInv = new Invoice(other.Id, "INV-2", InvoiceTypes.Standard, new DateOnly(2026, 12, 1), "EUR");
        foreignInv.AssignTenant(tenant.Id);
        harness.Invoices.Items.Add(inv);
        harness.Invoices.Items.Add(proforma);
        harness.Invoices.Items.Add(foreignInv);

        var item = new InvoiceItem(inv.Id, "Consulting", 2m, 100m, 22m);
        item.SetAmounts(0m, 200m);
        harness.InvoiceItems.Items.Add(item);

        var listHandler = new ListPortalInvoicesQueryHandler(harness.TokenService, harness.Invoices, harness.InvoiceItems, harness.GridQuery);
        var list = await listHandler.Handle(new ListPortalInvoicesQuery(sessionToken, GridRequest.Default, InvoiceStatuses.Unpaid), CancellationToken.None);

        Assert.NotNull(list.Page);
        var listed = Assert.Single(list.Page.Items);
        Assert.Equal("INV-1", listed.InvoiceNumber);
        Assert.NotNull(listed.Items);
        Assert.Single(listed.Items);

        var showHandler = new GetPortalInvoiceQueryHandler(harness.TokenService, harness.Invoices, harness.InvoiceItems);
        var shown = await showHandler.Handle(new GetPortalInvoiceQuery(sessionToken, inv.Id), CancellationToken.None);
        Assert.Equal("INV-1", shown.InvoiceNumber);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => showHandler.Handle(new GetPortalInvoiceQuery(sessionToken, foreignInv.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Checkout_CreatesReusesCancelsAndValidates()
    {
        var validator = new CreatePortalInvoiceCheckoutCommandValidator();
        Assert.False((await validator.ValidateAsync(new CreatePortalInvoiceCheckoutCommand("t", Guid.NewGuid(), "bitcoin"))).IsValid);
        Assert.True((await validator.ValidateAsync(new CreatePortalInvoiceCheckoutCommand("t", Guid.NewGuid(), PortalPaymentMethods.Twint))).IsValid);
        Assert.True((await validator.ValidateAsync(new CreatePortalInvoiceCheckoutCommand("t", Guid.NewGuid(), null))).IsValid);

        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var (sessionToken, _) = harness.SeedToken(contact, PortalAccessToken.SessionTokenType);

        var inv = new Invoice(contact.Id, "INV-1", InvoiceTypes.Standard, new DateOnly(2026, 12, 1), "CHF");
        inv.AssignTenant(tenant.Id);
        inv.SetTotals(100m, 0m, 100m, 8.1m, 108.10m);

        var proforma = new Invoice(contact.Id, "PRO-1", InvoiceTypes.Proforma, new DateOnly(2026, 12, 1), "CHF");
        proforma.AssignTenant(tenant.Id);
        proforma.SetTotals(100m, 0m, 100m, 8.1m, 108.10m);

        harness.Invoices.Items.Add(inv);
        harness.Invoices.Items.Add(proforma);

        var handler = new CreatePortalInvoiceCheckoutCommandHandler(harness.TokenService, harness.Invoices, harness.PaymentLinks, harness.UnitOfWork.Object);

        // Creates link for card
        var first = await handler.Handle(new CreatePortalInvoiceCheckoutCommand(sessionToken, inv.Id, PortalPaymentMethods.Card), CancellationToken.None);
        Assert.Equal("local", first.Provider);
        Assert.Equal(PortalPaymentMethods.Card, first.PaymentMethod);
        Assert.Equal(108.10m, first.Amount);

        // Reuses same open link when method is null or same
        var reused = await handler.Handle(new CreatePortalInvoiceCheckoutCommand(sessionToken, inv.Id, null), CancellationToken.None);
        Assert.Equal(first.Url, reused.Url);
        Assert.Single(harness.PaymentLinks.Items);

        // Cancels and creates new link when method changes
        var switched = await handler.Handle(new CreatePortalInvoiceCheckoutCommand(sessionToken, inv.Id, PortalPaymentMethods.Twint), CancellationToken.None);
        Assert.Equal(PortalPaymentMethods.Twint, switched.PaymentMethod);
        Assert.NotEqual(first.Url, switched.Url);
        Assert.Equal(PortalPaymentLink.CancelledStatus, harness.PaymentLinks.Items[0].Status);

        // Proforma -> 422
        _ = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(new CreatePortalInvoiceCheckoutCommand(sessionToken, proforma.Id, null), CancellationToken.None));

        // Unknown invoice -> 404
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new CreatePortalInvoiceCheckoutCommand(sessionToken, Guid.NewGuid(), null), CancellationToken.None));
    }
}
