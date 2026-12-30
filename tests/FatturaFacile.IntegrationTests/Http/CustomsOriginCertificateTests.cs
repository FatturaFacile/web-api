// <copyright file="CustomsOriginCertificateTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Preferential origin certificates, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CustomsOriginCertificateTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Certificates = CustomsTestSupport.Root + "/origin-certificates";

    /// <summary>A certificate is proposed, issued, printed, replaced and cancelled; it is never issued twice.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Certificate_FollowsItsLifeCycle()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsCertificate");

        // The goods leave Italy for Switzerland: a preference needs two countries
        await factory.SetCountryAsync(world.Tenant, "IT", "EUR");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (invoice, item) = await SeedInvoiceAsync(world, "84714100", InvoiceItem.OriginPreferential);
        var body = new { invoice_id = invoice, certificate_type = "eur1", issuing_authority = "Customs Office", issuing_place = "Roma", issued_on = "2026-03-01", lines = new[] { new { invoice_item_id = item, gross_weight_kg = 12.5 } } };

        using var eligibility = await client.GetAtAsync($"{Certificates}/eligibility?invoice_id={invoice}");
        using var created = await client.PostJsonAsync(Certificates, body);
        var certificate = await created.DataAsync(HttpStatusCode.Created);
        var one = $"{Certificates}/{CustomsTestSupport.Id(certificate)}";
        using var twice = await client.PostJsonAsync(Certificates, body);
        using var shown = await client.GetAtAsync(one);
        using var printed = await client.GetAtAsync(one + "/pdf?language=it_de");
        using var badLanguage = await client.GetAtAsync(one + "/pdf?language=it_es");
        using var noReason = await client.PostJsonAsync(one + "/replace", new { });
        using var replaced = await client.PostJsonAsync(one + "/replace", new { reason = "Wrong weight", issued_on = "2026-04-01", remarks = "Corrected" });
        var copy = await replaced.DataAsync(HttpStatusCode.Created);
        var two = $"{Certificates}/{CustomsTestSupport.Id(copy)}";
        using var old = await client.PostJsonAsync(one + "/cancel", new { reason = "x" });
        using var cancelled = await client.PostJsonAsync(two + "/cancel", new { reason = "Withdrawn" });
        using var listed = await client.GetAtAsync($"{Certificates}?invoice_id={invoice}&search=EUR1&certificate_type=eur1");
        using var onlyReplaced = await client.GetAtAsync(Certificates + "?status=replaced");
        using var badStatus = await client.GetAtAsync(Certificates + "?status=draft");

        var offer = await eligibility.DataAsync();
        Assert.Contains("eur1", offer.GetProperty("allowed_types").EnumerateArray().Select(t => t.GetString()));
        Assert.Equal(0, offer.GetProperty("missing_hs_codes").GetInt32());
        Assert.Equal("P", offer.GetProperty("lines")[0].GetProperty("origin_criterion").GetString());
        Assert.Equal("EUR1-2026-00001", certificate.GetProperty("certificate_number").GetString());
        Assert.Equal("2026-07-01", certificate.GetProperty("valid_until").GetString());
        Assert.True(certificate.GetProperty("is_expired").GetBoolean());
        Assert.Equal("CH", certificate.GetProperty("destination_country").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(12.5m, (await shown.DataAsync()).GetProperty("lines")[0].GetProperty("gross_weight_kg").GetDecimal());
        Assert.Equal("application/pdf", printed.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLanguage.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal("EUR1-2026-00002", copy.GetProperty("certificate_number").GetString());
        Assert.Equal("Corrected", copy.GetProperty("remarks").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, old.StatusCode);
        Assert.Equal("cancelled", (await cancelled.DataAsync()).GetProperty("status").GetString());
        var rows = await listed.DataAsync();
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal(1, rows[0].GetProperty("lines_count").GetInt32());
        Assert.Equal(1, (await onlyReplaced.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
    }

    /// <summary>Missing codes, goods without preference, wrong types and foreign invoices are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Certificate_Rules_AreEnforced()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsCertificateRules");
        var other = await factory.SeedSdiWorldAsync("CustomsCertificateOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var (noCode, _) = await SeedInvoiceAsync(world, null, InvoiceItem.OriginPreferential);
        var (plain, _) = await SeedInvoiceAsync(world, "84714100", InvoiceItem.OriginNonPreferential);

        static object Body(Guid invoice, string type = "eur1") => new { invoice_id = invoice, certificate_type = type, issuing_authority = "Customs Office" };

        using var missingCode = await client.PostJsonAsync(Certificates, Body(noCode));
        using var noLines = await client.PostJsonAsync(Certificates, Body(plain));
        using var notProvided = await client.PostJsonAsync(Certificates, Body(noCode, "atr"));
        using var empty = await client.PostJsonAsync(Certificates, new { });
        using var foreign = await stranger.PostJsonAsync(Certificates, Body(noCode));
        using var declaration = await client.PostJsonAsync(Certificates, new { invoice_id = noCode, certificate_type = "eur1", issuing_authority = "x", declaration_id = Guid.NewGuid() });
        using var noInvoice = await client.GetAtAsync(Certificates + "/eligibility");
        using var unknown = await client.GetAtAsync($"{Certificates}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingCode.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noLines.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notProvided.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, declaration.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noInvoice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    private Task<(Guid Invoice, Guid Item)> SeedInvoiceAsync(SdiWorld world, string? taric, string originType) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var suffix = Guid.NewGuid().ToString("N")[..8];
            var agreement = new FreeTradeAgreement("T" + suffix);
            agreement.SetPartnerCountries(["IT", "CH"]);
            agreement.SetProofTypes(["EUR1"]);
            agreement.SetActive(isActive: true);
            _ = context.Add(agreement);

            var contact = new Contact(ContactTypes.Customer, "CH");
            contact.SetLegalProfile(LegalTypes.Company, "Buyer " + suffix, null, null);
            contact.AssignTenant(world.Tenant);
            _ = context.Contacts.Add(contact);

            var invoice = new Invoice(contact.Id, "INV-" + suffix, InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "CHF");
            invoice.AssignTenant(world.Tenant);
            invoice.ApplyOriginDeclaration(agreement.Id, null, dutyExemptionEligible: false);
            _ = context.Invoices.Add(invoice);

            var item = new InvoiceItem(invoice.Id, "Computer", 2m, 100m, 0m);
            item.AssignTenant(world.Tenant);
            item.SetAmounts(0m, 200m);
            item.SetCustoms(taric, "IT", originType, null);
            _ = context.InvoiceItems.Add(item);
            _ = await context.SaveChangesAsync();
            return (invoice.Id, item.Id);
        });
}
