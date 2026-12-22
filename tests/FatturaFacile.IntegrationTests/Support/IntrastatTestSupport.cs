// <copyright file="IntrastatTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds and helpers of the INTRASTAT HTTP tests.</summary>
public static class IntrastatTestSupport
{
    /// <summary>The root of the routes.</summary>
    public const string Root = "/api/v1/intrastat";

    /// <summary>The route of the declarations.</summary>
    public const string Declarations = Root + "/declarations";

    /// <summary>Adds a member of the company who is denied the INTRASTAT module.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <returns>The e-mail of the member.</returns>
    public static Task<string> AddIntrastatDeniedMemberAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return AddDeniedCoreAsync(factory, tenant);
    }

    /// <summary>Creates a declaration through the API.</summary>
    /// <param name="client">The client of the owner.</param>
    /// <param name="configure">Changes the body.</param>
    /// <returns>The identifier of the declaration.</returns>
    public static Task<string> CreateDeclarationAsync(this HttpClient client, Action<Dictionary<string, object?>>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateDeclarationCoreAsync(client, configure);
    }

    /// <summary>Adds a line to a declaration through the API.</summary>
    /// <param name="client">The client of the owner.</param>
    /// <param name="declaration">The declaration.</param>
    /// <param name="configure">Changes the body.</param>
    /// <returns>The identifier of the line.</returns>
    public static Task<string> CreateLineAsync(this HttpClient client, string declaration, Action<Dictionary<string, object?>>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateLineCoreAsync(client, declaration, configure);
    }

    /// <summary>Stores a declaration of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="configure">Changes the row before it is stored.</param>
    /// <returns>The identifier of the row.</returns>
    public static Task<Guid> AddDeclarationRowAsync(this ApiFactory factory, Guid tenant, Action<IntrastatDeclaration>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var declaration = new IntrastatDeclaration { Year = 2026, Period = 3, ReferenceNumber = 1 };
            configure?.Invoke(declaration);
            declaration.AssignTenant(tenant);
            _ = ctx.Set<IntrastatDeclaration>().Add(declaration);
            _ = await ctx.SaveChangesAsync();
            return declaration.Id;
        });
    }

    /// <summary>Stores a line of a declaration.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="declaration">The declaration.</param>
    /// <param name="configure">Changes the row before it is stored.</param>
    /// <returns>The identifier of the row.</returns>
    public static Task<Guid> AddLineRowAsync(this ApiFactory factory, Guid tenant, Guid declaration, Action<IntrastatDeclarationLine>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var line = new IntrastatDeclarationLine { DeclarationId = declaration, Section = 1, LineNumber = 1, PartnerCountryCode = "DE", AmountEur = 100 };
            configure?.Invoke(line);
            line.AssignTenant(tenant);
            _ = ctx.Set<IntrastatDeclarationLine>().Add(line);
            _ = await ctx.SaveChangesAsync();
            return line.Id;
        });
    }

    /// <summary>Stores a customer or a supplier of a country.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="name">The name.</param>
    /// <param name="country">The ISO code of the country.</param>
    /// <param name="vat">The VAT number, with its country prefix.</param>
    /// <param name="type">The type of the contact.</param>
    /// <returns>The identifier of the contact.</returns>
    public static Task<Guid> AddPartnerAsync(this ApiFactory factory, Guid tenant, string name, string country, string? vat, string type = ContactTypes.Customer)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = new Contact(type, country);
            contact.SetLegalProfile(LegalTypes.Company, name, null, null);
            contact.SetFiscalIdentifiers(vat, null, null, null);
            contact.AssignTenant(tenant);
            _ = ctx.Contacts.Add(contact);
            _ = await ctx.SaveChangesAsync();
            return contact.Id;
        });
    }

    /// <summary>Stores a posted sales invoice, or credit note, with its rows.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="customer">The customer.</param>
    /// <param name="number">The number of the invoice.</param>
    /// <param name="date">The date of the invoice.</param>
    /// <param name="rows">The rows.</param>
    /// <param name="options">What is not the usual.</param>
    /// <returns>The identifier of the invoice.</returns>
    public static Task<Guid> AddSalesInvoiceAsync(this ApiFactory factory, Guid tenant, Guid customer, string number, DateOnly date, IReadOnlyList<IntrastatRowSeed> rows, IntrastatInvoiceOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(rows);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var settings = options ?? new IntrastatInvoiceOptions();
            var type = settings.CreditNote ? InvoiceTypes.CreditNote : InvoiceTypes.Standard;
            var invoice = new Invoice(customer, number, type, date, settings.Currency);
            invoice.AssignTenant(tenant);
            if (settings.Rate is { } rate)
            {
                invoice.SetExchangeRate(rate, "test");
            }

            if (settings.Related is { } related)
            {
                invoice.SetSources(null, null, null, null, related);
            }

            if (settings.Incoterm is { } incoterm)
            {
                invoice.SetForeignTrade(incoterm, null, null, null, null, null, dutyExemptionEligible: false);
            }

            var total = rows.Sum(r => r.Total);
            invoice.SetTotals(total, 0m, total, 0m, total);
            if (settings.Post)
            {
                invoice.Issue(DateTime.UtcNow, by: null);
            }

            _ = ctx.Invoices.Add(invoice);
            var position = 0;
            foreach (var row in rows)
            {
                position++;
                var item = new InvoiceItem(invoice.Id, row.Description, row.Quantity, row.Total / row.Quantity, 0m);
                item.AssignTenant(tenant);
                item.SetPosition(position);
                item.SetProduct(row.Product);
                item.SetAmounts(0m, row.Total);
                item.SetCustoms(row.Taric, row.Origin, null, null);
                _ = ctx.InvoiceItems.Add(item);
            }

            _ = await ctx.SaveChangesAsync();
            return invoice.Id;
        });
    }

    /// <summary>Stores a received invoice, or credit note, with its rows.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="number">The number of the invoice.</param>
    /// <param name="date">The date of the invoice.</param>
    /// <param name="rows">The rows.</param>
    /// <param name="options">What is not the usual.</param>
    /// <returns>The identifier of the invoice.</returns>
    public static Task<Guid> AddPurchaseInvoiceAsync(this ApiFactory factory, Guid tenant, Guid supplier, string number, DateOnly date, IReadOnlyList<IntrastatRowSeed> rows, IntrastatInvoiceOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(rows);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var settings = options ?? new IntrastatInvoiceOptions();
            var invoice = new PassiveInvoice(supplier, number, date);
            invoice.AssignTenant(tenant);
            invoice.SetKind(settings.CreditNote ? PassiveInvoiceStatuses.CreditNoteDocumentType : PassiveInvoiceStatuses.InvoiceDocumentType, settings.Currency);
            invoice.SetTerms(null, settings.Rate);
            _ = ctx.PassiveInvoices.Add(invoice);
            var line = 0;
            foreach (var row in rows)
            {
                line++;
                var entity = new PassiveInvoiceLine(invoice.Id, line, row.Description, row.Total, row.Total, 0m);
                entity.AssignTenant(tenant);
                _ = ctx.Set<PassiveInvoiceLine>().Add(entity);
            }

            _ = await ctx.SaveChangesAsync();
            return invoice.Id;
        });
    }

    /// <summary>Reads the stored declarations of a tenant, without the query filters.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The rows, deleted ones included.</returns>
    public static Task<IReadOnlyList<IntrastatDeclaration>> ReadDeclarationRowsAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<IntrastatDeclaration>>(async ctx =>
            await ctx.Set<IntrastatDeclaration>().IgnoreQueryFilters().AsNoTracking().Where(d => d.TenantId == tenant).ToListAsync());
    }

    /// <summary>Reads the stored lines of a declaration, without the query filters.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="declaration">The declaration.</param>
    /// <returns>The rows, deleted ones included.</returns>
    public static Task<IReadOnlyList<IntrastatDeclarationLine>> ReadLineRowsAsync(this ApiFactory factory, Guid declaration)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<IntrastatDeclarationLine>>(async ctx =>
            await ctx.Set<IntrastatDeclarationLine>().IgnoreQueryFilters().AsNoTracking().Where(l => l.DeclarationId == declaration).OrderBy(l => l.Section).ThenBy(l => l.LineNumber).ToListAsync());
    }

    /// <summary>Stores a product profile of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="product">The product.</param>
    /// <param name="configure">Changes the row before it is stored.</param>
    /// <returns>The identifier of the row.</returns>
    public static Task<Guid> AddProfileRowAsync(this ApiFactory factory, Guid tenant, Guid product, Action<IntrastatProductProfile>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var profile = new IntrastatProductProfile { ProductId = product };
            configure?.Invoke(profile);
            profile.AssignTenant(tenant);
            _ = ctx.Set<IntrastatProductProfile>().Add(profile);
            _ = await ctx.SaveChangesAsync();
            return profile.Id;
        });
    }

    /// <summary>Reads the stored profiles of a tenant, without the query filters.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The rows, deleted ones included.</returns>
    public static Task<IReadOnlyList<IntrastatProductProfile>> ReadProfileRowsAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<IntrastatProductProfile>>(async ctx =>
            await ctx.Set<IntrastatProductProfile>().IgnoreQueryFilters().AsNoTracking().Where(p => p.TenantId == tenant).ToListAsync());
    }

    /// <summary>Stores a transmission of a declaration.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="declaration">The declaration.</param>
    /// <param name="attemptedAt">When the attempt was made.</param>
    /// <returns>The identifier of the row.</returns>
    public static Task<Guid> AddTransmissionRowAsync(this ApiFactory factory, Guid tenant, Guid declaration, DateTime attemptedAt)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var transmission = new IntrastatTransmission { DeclarationId = declaration, FileName = "seed.txt", ContentSha256 = new string('a', 64), AttemptedAt = attemptedAt };
            transmission.AssignTenant(tenant);
            _ = ctx.Set<IntrastatTransmission>().Add(transmission);
            _ = await ctx.SaveChangesAsync();
            return transmission.Id;
        });
    }

    /// <summary>Reads the stored transmissions of a declaration, without the query filters.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="declaration">The declaration.</param>
    /// <returns>The rows.</returns>
    public static Task<IReadOnlyList<IntrastatTransmission>> ReadTransmissionRowsAsync(this ApiFactory factory, Guid declaration)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<IntrastatTransmission>>(async ctx =>
            await ctx.Set<IntrastatTransmission>().IgnoreQueryFilters().AsNoTracking().Where(t => t.DeclarationId == declaration).ToListAsync());
    }

    /// <summary>Creates a declaration that passes the checks: the obligated party is set and it has one complete line of goods.</summary>
    /// <param name="client">The client of the owner.</param>
    /// <param name="configure">Changes the body of the declaration.</param>
    /// <returns>The identifier of the declaration.</returns>
    public static Task<string> CreateReadyDeclarationAsync(this HttpClient client, Action<Dictionary<string, object?>>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateReadyCoreAsync(client, configure);
    }

    /// <summary>Reads the data of a response and checks its status.</summary>
    /// <param name="response">The response.</param>
    /// <param name="expected">The expected status.</param>
    /// <returns>The data member of the response.</returns>
    public static Task<JsonElement> IntrastatDataAsync(this HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        ArgumentNullException.ThrowIfNull(response);
        return ReadDataAsync(response, expected);
    }

    private static async Task<JsonElement> ReadDataAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"Expected {expected} but got {response.StatusCode}: {body}");
        using var document = JsonDocument.Parse(body);
        return document.RootElement.GetProperty("data").Clone();
    }

    private static async Task<string> CreateDeclarationCoreAsync(HttpClient client, Action<Dictionary<string, object?>>? configure)
    {
        var body = new Dictionary<string, object?> { ["flow"] = "sales", ["year"] = 2026, ["periodicity"] = "M", ["period"] = 3 };
        configure?.Invoke(body);
        using var response = await client.PostAsJsonAsync(new Uri(Declarations, UriKind.Relative), body);
        return (await response.IntrastatDataAsync(HttpStatusCode.Created)).Id();
    }

    private static async Task<string> CreateReadyCoreAsync(HttpClient client, Action<Dictionary<string, object?>>? configure)
    {
        var id = await client.CreateDeclarationAsync(body =>
        {
            body["obligated_vat_number"] = "12345678901";
            configure?.Invoke(body);
        });
        _ = await client.CreateLineAsync(id, line =>
        {
            line["partner_vat_number"] = "123456789";
            line["transaction_nature_a"] = "1";
            line["transaction_nature_b"] = "1";
            line["cn8_code"] = "84713000";
        });
        return id;
    }

    private static async Task<string> CreateLineCoreAsync(HttpClient client, string declaration, Action<Dictionary<string, object?>>? configure)
    {
        var body = new Dictionary<string, object?> { ["section"] = 1, ["partner_country_code"] = "DE", ["amount_eur"] = 1000 };
        configure?.Invoke(body);
        using var response = await client.PostAsJsonAsync(new Uri($"{Declarations}/{declaration}/lines", UriKind.Relative), body);
        return (await response.IntrastatDataAsync(HttpStatusCode.Created)).Id();
    }

    private static async Task<string> AddDeniedCoreAsync(ApiFactory factory, Guid tenant)
    {
        var (_, email) = await factory.AddMemberAsync(tenant, "IntrastatDenied", TenantRoles.Member, "deny:intrastat");
        return email;
    }
}
