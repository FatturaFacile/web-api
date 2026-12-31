// <copyright file="PortalAccessAndAppointmentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Portal.Access;
using FatturaFacile.Application.Portal.Appointments;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Application.Portal;

public sealed class PortalAccessAndAppointmentsTests
{
    [Fact]
    public async Task Access_WithValidToken_ReturnsCustomerAndSummaryCounts()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id, companyName: null);
        var (token, _) = harness.SeedToken(contact);

        var draftQuote = new Quote(contact.Id, "Q-1", new DateOnly(2026, 12, 1), "EUR");
        draftQuote.AssignTenant(tenant.Id);
        harness.Quotes.Items.Add(draftQuote);

        var unpaidInvoice = new Invoice(contact.Id, "INV-1", InvoiceTypes.Standard, new DateOnly(2026, 12, 1), "EUR");
        unpaidInvoice.AssignTenant(tenant.Id);
        harness.Invoices.Items.Add(unpaidInvoice);

        var openTicket = new PortalTicket(contact.Id, "Help");
        openTicket.AssignTenant(tenant.Id);
        harness.Tickets.Items.Add(openTicket);

        var closedTicket = new PortalTicket(contact.Id, "Done", "closed");
        closedTicket.AssignTenant(tenant.Id);
        harness.Tickets.Items.Add(closedTicket);

        var upcoming = new PortalAppointment(contact.Id, "APT-1", "Visit", harness.Time.GetUtcNow().UtcDateTime.AddDays(1));
        upcoming.AssignTenant(tenant.Id);
        harness.Appointments.Items.Add(upcoming);

        var handler = new GetPortalAccessQueryHandler(
            harness.TokenService,
            harness.Contacts,
            harness.Quotes,
            harness.Invoices,
            harness.Tickets,
            harness.Appointments,
            harness.Time);

        var result = await handler.Handle(new GetPortalAccessQuery(token, "10.0.0.1", "TestAgent"), CancellationToken.None);

        Assert.Equal(contact.Id, result.Customer.Id);
        Assert.Equal("Mario Rossi", result.Customer.Name);
        Assert.Equal(1, result.Summary.PendingQuotes);
        Assert.Equal(1, result.Summary.UnpaidInvoices);
        Assert.Equal(1, result.Summary.OpenTickets);
        Assert.Equal(1, result.Summary.UpcomingAppointments);
        Assert.Single(harness.ActivityLogs.Added);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Access_WithUnknownOrExpiredOrDedicatedToken_ThrowsExpectedExceptions()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var (expired, _) = harness.SeedToken(contact, lifetime: TimeSpan.FromMinutes(-5));
        var (dedicated, _) = harness.SeedToken(contact, tokenType: PortalAccessToken.SessionTokenType);

        var handler = new GetPortalAccessQueryHandler(
            harness.TokenService,
            harness.Contacts,
            harness.Quotes,
            harness.Invoices,
            harness.Tickets,
            harness.Appointments,
            harness.Time);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetPortalAccessQuery("missing"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetPortalAccessQuery(dedicated), CancellationToken.None));
        _ = await Assert.ThrowsAsync<GoneException>(() => handler.Handle(new GetPortalAccessQuery(expired), CancellationToken.None));
    }

    [Fact]
    public async Task ListAppointments_FiltersVisibleAndParsesTechniciansAndEnforcesScope()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var (token, _) = harness.SeedToken(contact);

        var visible = new PortalAppointment(contact.Id, "APT-1", "Site Visit", harness.Time.GetUtcNow().UtcDateTime.AddHours(2));
        visible.AssignTenant(tenant.Id);
        visible.SetSchedule("Desc", null, false, "Via Roma 1");
        visible.SetPortalDetails("Ring bell", "confirmed", /*lang=json,strict*/ "[{\"name\":\"Luca\",\"role\":\"lead\"}]", true);
        harness.Appointments.Items.Add(visible);

        var hidden = new PortalAppointment(contact.Id, "APT-2", "Internal", harness.Time.GetUtcNow().UtcDateTime.AddHours(3));
        hidden.AssignTenant(tenant.Id);
        hidden.SetPortalDetails(null, null, "invalid-json", false);
        harness.Appointments.Items.Add(hidden);

        var handler = new ListPortalAppointmentsQueryHandler(harness.TokenService, harness.Appointments);

        var list = await handler.Handle(new ListPortalAppointmentsQuery(token), CancellationToken.None);

        var item = Assert.Single(list);
        Assert.Equal("APT-1", item.AppointmentNumber);
        Assert.Single(item.Technicians);
        Assert.Equal("Luca", item.Technicians[0].Name);

        var (wrongScopeToken, _) = harness.SeedToken(contact, scopeType: "Quote", scopeId: Guid.NewGuid());
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new ListPortalAppointmentsQuery(wrongScopeToken), CancellationToken.None));

        var (scopedToken, _) = harness.SeedToken(contact, scopeType: "Appointment", scopeId: visible.Id);
        var scopedList = await handler.Handle(new ListPortalAppointmentsQuery(scopedToken), CancellationToken.None);
        Assert.Single(scopedList);
    }

    [Fact]
    public void CarrierTrackingUrl_ResolvesKnownAndUnknownCarriers()
    {
        Assert.Contains("dhl.com", CarrierTrackingUrl.For("DHL Express", "123 456"), StringComparison.Ordinal);
        Assert.Contains("post.ch", CarrierTrackingUrl.For("Swiss Post", "99.123"), StringComparison.Ordinal);
        Assert.Null(CarrierTrackingUrl.For("Unknown Carrier", "123"));
        Assert.Null(CarrierTrackingUrl.For("DHL", "   "));
        Assert.Null(CarrierTrackingUrl.For(null, "123"));
    }
}
