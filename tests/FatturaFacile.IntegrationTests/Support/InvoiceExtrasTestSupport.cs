// <copyright file="InvoiceExtrasTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Arranges what the SDI, QR-bill, customs and reminder routes of the sales invoices need.
/// </summary>
public static class InvoiceExtrasTestSupport
{
    /// <summary>
    /// A valid QR-IBAN.
    /// </summary>
    public const string QrIban = "CH4431999123000889012";

    /// <summary>
    /// Gives the company of a world a QR-IBAN, a creditor address and a country.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="country">The country of the company.</param>
    /// <returns>The company identifier.</returns>
    public static Task<Guid> UseSwissPaymentsAsync(this ApiFactory factory, Guid tenantId, string country = "CH")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await ctx.Tenants.SingleAsync(t => t.Id == tenantId);
            tenant.ChangeCountry(country);
            tenant.ChangeQrIban(QrIban);
            _ = tenant.UpdatePreferences("company", new Dictionary<string, JsonElement>(StringComparer.Ordinal)
            {
                ["street"] = JsonSerializer.SerializeToElement("Bahnweg"),
                ["house_number"] = JsonSerializer.SerializeToElement("7"),
                ["postal_code"] = JsonSerializer.SerializeToElement("8000"),
                ["city"] = JsonSerializer.SerializeToElement("Zurich"),
            });
            await ctx.SaveChangesAsync();
            return tenantId;
        });
    }

    /// <summary>
    /// Changes the country and the e-mail address of a customer.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="contactId">The customer.</param>
    /// <param name="country">The country.</param>
    /// <param name="email">The e-mail address.</param>
    /// <returns>The customer identifier.</returns>
    public static Task<Guid> ReachCustomerAsync(this ApiFactory factory, Guid contactId, string country, string? email)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = await ctx.Contacts.IgnoreQueryFilters().SingleAsync(c => c.Id == contactId);
            contact.ChangeCountry(country);
            contact.SetChannels(email, phone: null);
            await ctx.SaveChangesAsync();
            return contactId;
        });
    }

    /// <summary>
    /// Adds an agreement between two countries with its declaration templates.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="code">The unique code.</param>
    /// <param name="exporter">The first country.</param>
    /// <param name="importer">The second country.</param>
    /// <returns>The agreement identifier.</returns>
    public static Task<Guid> AddAgreementAsync(this ApiFactory factory, string code, string exporter, string importer)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var agreement = new FreeTradeAgreement(code);
            agreement.Rename(new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = code });
            agreement.SetPartnerCountries([exporter, importer]);
            agreement.SetProofTypes(["invoice_declaration"]);
            agreement.SetThresholds(6000m, 10300m);
            agreement.SetExporterSupport(approvedExporter: true, rex: false);
            agreement.SetDeclarationTemplates(new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = "Exporter {customs_auth_number} of {preferential_origin} origin" });
            agreement.SetDeclarationTemplatesNoAuth(new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = "Goods of {preferential_origin} origin" });
            ctx.FreeTradeAgreements.Add(agreement);
            await ctx.SaveChangesAsync();
            return agreement.Id;
        });
    }

    /// <summary>
    /// The body of an invoice with one preferential goods line.
    /// </summary>
    /// <param name="contact">The customer.</param>
    /// <param name="currency">The currency.</param>
    /// <returns>The body.</returns>
    public static object GoodsBody(Guid contact, string currency = "EUR") => new
    {
        contact_id = contact,
        invoice_type = "standard",
        date = "2026-03-01",
        due_date = "2026-03-31",
        currency,
        exchange_rate = 1m,
        jurisdiction = "IT",
        items = new[]
        {
            new { description = "Pump", quantity = 2m, unit_price = 50m, tax_rate = 22m, taric_code = "84137081", country_of_origin = "CH", origin_type = "preferential" },
        },
    };
}
