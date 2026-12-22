// <copyright file="PortalDashboardAndOrdersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Portal.Dashboard;
using FatturaFacile.Application.Portal.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Application.Portal;

public sealed class PortalDashboardAndOrdersTests
{
    [Fact]
    public async Task Dashboard_ComputesBalancesOverduePendingQuotesAndShipments()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var other = harness.SeedContact(tenant.Id, "Other");
        var (sessionToken, _) = harness.SeedToken(contact, PortalAccessToken.SessionTokenType);

        // Overdue unpaid EUR invoice
        var eurInv = new Invoice(contact.Id, "INV-EUR-1", InvoiceTypes.Standard, new DateOnly(2026, 11, 1), "EUR");
        eurInv.AssignTenant(tenant.Id);
        eurInv.SetDueDate(new DateOnly(2026, 12, 1));
        eurInv.SetTotals(100m, 0m, 100m, 22m, 122m);
        harness.Invoices.Items.Add(eurInv);

        // Not-overdue partially paid CHF invoice
        var chfInv = new Invoice(contact.Id, "INV-CHF-1", InvoiceTypes.Standard, new DateOnly(2026, 12, 15), "CHF");
        chfInv.AssignTenant(tenant.Id);
        chfInv.SetDueDate(new DateOnly(2027, 1, 15));
        chfInv.SetTotals(200m, 0m, 200m, 0m, 200m);
        chfInv.ApplyCollected(50m);
        harness.Invoices.Items.Add(chfInv);

        // Paid & Proforma & Foreign (excluded)
        var paidInv = new Invoice(contact.Id, "INV-PAID", InvoiceTypes.Standard, new DateOnly(2026, 12, 1), "EUR");
        paidInv.AssignTenant(tenant.Id);
        paidInv.SetTotals(50m, 0m, 50m, 0m, 50m);
        paidInv.ApplyCollected(50m);
        harness.Invoices.Items.Add(paidInv);

        var proforma = new Invoice(contact.Id, "PRO-1", InvoiceTypes.Proforma, new DateOnly(2026, 12, 1), "EUR");
        proforma.AssignTenant(tenant.Id);
        proforma.SetTotals(99m, 0m, 99m, 0m, 99m);
        harness.Invoices.Items.Add(proforma);

        var foreignInv = new Invoice(other.Id, "INV-OTHER", InvoiceTypes.Standard, new DateOnly(2026, 11, 1), "EUR");
        foreignInv.AssignTenant(tenant.Id);
        foreignInv.SetTotals(500m, 0m, 500m, 0m, 500m);
        harness.Invoices.Items.Add(foreignInv);

        // Quotes: sent included; draft/accepted/foreign excluded
        var sentQuote = new Quote(contact.Id, "Q-SENT", new DateOnly(2026, 12, 10), "EUR");
        sentQuote.AssignTenant(tenant.Id);
        sentQuote.ChangeStatus(QuoteStatus.Sent);
        sentQuote.SetTotals(100m, 0m, 100m, 22m, 122m);
        harness.Quotes.Items.Add(sentQuote);

        var draftQuote = new Quote(contact.Id, "Q-DRAFT", new DateOnly(2026, 12, 11), "EUR");
        draftQuote.AssignTenant(tenant.Id);
        harness.Quotes.Items.Add(draftQuote);

        // Delivery notes
        var activeDdt = new DeliveryNote(contact.Id, "DDT-1", new DateOnly(2026, 12, 12));
        activeDdt.AssignTenant(tenant.Id);
        activeDdt.SetCarrier("DHL", null, null, "TRK-1");
        harness.DeliveryNotes.Items.Add(activeDdt);

        var handler = new GetPortalDashboardQueryHandler(
            harness.TokenService,
            harness.Contacts,
            harness.Invoices,
            harness.Quotes,
            harness.DeliveryNotes,
            harness.Time);

        var result = await handler.Handle(new GetPortalDashboardQuery(sessionToken), CancellationToken.None);

        Assert.Equal(contact.Id, result.Customer.Id);
        Assert.Equal("IT", result.Customer.Country);
        Assert.Equal(2, result.OpenInvoices);
        Assert.Equal(1, result.OverdueInvoices);
        Assert.Equal("122.00", Assert.Single(result.OpenBalance, b => string.Equals(b.Currency, "EUR", StringComparison.Ordinal)).Amount);
        Assert.Equal("150.00", Assert.Single(result.OpenBalance, b => string.Equals(b.Currency, "CHF", StringComparison.Ordinal)).Amount);
        Assert.Equal("Q-SENT", Assert.Single(result.PendingQuotes).QuoteNumber);
        var shipment = Assert.Single(result.RecentShipments);
        Assert.Equal("DDT-1", shipment.DdtNumber);
        Assert.Contains("dhl.com", shipment.Shipment.TrackingUrl, StringComparison.Ordinal);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(new GetPortalDashboardQuery(null), CancellationToken.None));

        harness.Contacts.Items.Remove(contact);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetPortalDashboardQuery(sessionToken), CancellationToken.None));
    }

    [Fact]
    public async Task Orders_ListAndShow_ExcludeDraftsRespectOwnershipAndAttachShipments()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var other = harness.SeedContact(tenant.Id, "Other");
        var (sessionToken, _) = harness.SeedToken(contact, PortalAccessToken.SessionTokenType);

        var order = new SalesOrder(contact.Id, "SO-001", new DateOnly(2026, 12, 1), "EUR");
        order.AssignTenant(tenant.Id);
        order.ChangeStatus(SalesOrderStatus.Confirmed);
        order.SetTotals(100m, 0m, 100m, 22m, 122m);
        harness.SalesOrders.Items.Add(order);

        var orderItem = new SalesOrderItem(order.Id, "Widget", 2m, 50m, 22m);
        orderItem.AssignTenant(tenant.Id);
        harness.SalesOrderItems.Items.Add(orderItem);

        var linkedDdt = new DeliveryNote(contact.Id, "DDT-SO-1", new DateOnly(2026, 12, 2));
        linkedDdt.AssignTenant(tenant.Id);
        linkedDdt.LinkOrder(order.Id);
        linkedDdt.SetCarrier("UPS", null, null, "1Z999");
        harness.DeliveryNotes.Items.Add(linkedDdt);

        var draftOrder = new SalesOrder(contact.Id, "SO-DRAFT", new DateOnly(2026, 12, 4), "EUR");
        draftOrder.AssignTenant(tenant.Id);
        harness.SalesOrders.Items.Add(draftOrder);

        var foreignOrder = new SalesOrder(other.Id, "SO-OTHER", new DateOnly(2026, 12, 5), "EUR");
        foreignOrder.AssignTenant(tenant.Id);
        foreignOrder.ChangeStatus(SalesOrderStatus.Confirmed);
        harness.SalesOrders.Items.Add(foreignOrder);

        var listHandler = new ListPortalOrdersQueryHandler(
            harness.TokenService,
            harness.SalesOrders,
            harness.SalesOrderItems,
            harness.DeliveryNotes,
            harness.GridQuery);

        var list = await listHandler.Handle(new ListPortalOrdersQuery(sessionToken, GridRequest.Default), CancellationToken.None);
        Assert.NotNull(list.Page);
        var listed = Assert.Single(list.Page.Items);
        Assert.Equal("SO-001", listed.OrderNumber);
        Assert.Single(listed.Items!);
        Assert.Single(listed.Shipments!);
        Assert.Equal("DDT-SO-1", listed.Shipments![0].DdtNumber);

        var showHandler = new GetPortalOrderQueryHandler(
            harness.TokenService,
            harness.SalesOrders,
            harness.SalesOrderItems,
            harness.DeliveryNotes);

        var shown = await showHandler.Handle(new GetPortalOrderQuery(sessionToken, order.Id), CancellationToken.None);
        Assert.Equal("SO-001", shown.OrderNumber);
        Assert.Single(shown.Items!);
        Assert.Single(shown.Shipments!);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => showHandler.Handle(new GetPortalOrderQuery(sessionToken, draftOrder.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => showHandler.Handle(new GetPortalOrderQuery(sessionToken, foreignOrder.Id), CancellationToken.None));
    }
}
