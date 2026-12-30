// <copyright file="CpqQuotesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Quoting.Documents;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The CPQ quote endpoints: drafts, reordering, issuing with the margin guardrail, revision comparison, conversion and documents.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class CpqQuotesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/cpq/quotes";

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var index = await client.GetAtAsync(Root);
        using var store = await client.PostAsJsonAsync(Root, new { customer_name = "Acme" });

        Assert.Equal(HttpStatusCode.Unauthorized, index.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, store.StatusCode);
    }

    [Fact]
    public async Task ReadOnlyUser_ReadsButCannotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqReader");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await owner.CreateAsync(Root, Draft());
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var list = await reader.GetAtAsync(Root);
        using var show = await reader.GetAtAsync($"{Root}/{created.Id()}");
        using var store = await reader.PostAsJsonAsync(Root, Draft());
        using var issue = await reader.PostAsJsonAsync($"{Root}/{created.Id()}/issue", new { });
        using var approve = await reader.PostAsJsonAsync($"{Root}/{created.Id()}/approve-and-issue", new { });

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, issue.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, approve.StatusCode);
    }

    [Fact]
    public async Task Store_CreatesTheNumberedDraftWithSectionsAndTotals()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqStore");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(Root, new
        {
            customer_name = "Acme SA",
            contact_id = contact,
            sections = new[] { new { key = "hw", title = "Hardware" } },
            lines = new[] { Line(section: "hw"), Line(description: "Setup", quantity: 1m, price: 50m, cost: 20m) },
        });

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("draft", 1), (data.GetProperty("status").GetString(), data.GetProperty("revision").GetInt32()));
        Assert.Matches(@"^OFF-\d{4}-\d{5}\.01$", data.GetProperty("quote_number").GetString());
        Assert.Equal(1, data.GetProperty("sections").GetArrayLength());
        Assert.Equal(2, data.GetProperty("lines").GetArrayLength());
        Assert.Equal(250m, data.GetProperty("totals").GetProperty("net").AsDecimal());
        Assert.Equal(contact.ToString(), data.GetProperty("contact_id").GetString());
    }

    [Fact]
    public async Task Store_WithAnInvalidBody_ReportsFieldErrors()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(Root, new
        {
            customer_email = "not-an-email",
            lines = new[] { new { line_type = "bogus", description = string.Empty, unit_price = -1 } },
        });

        var body = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True(body.HasError("customer_name"));
        Assert.True(body.HasError("customer_email"));
        Assert.True(body.HasError("lines.0.line_type"));
        Assert.True(body.HasError("lines.0.description"));
        Assert.True(body.HasError("lines.0.unit_price"));
    }

    [Fact]
    public async Task Update_ReplacesTheDraftContent_AndAFrozenRevisionRefusesIt()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.CreateAsync(Root, Draft());

        using var update = await client.PutAsJsonAsync($"{Root}/{created.Id()}", new { customer_name = "Renamed SA", lines = new[] { Line(quantity: 3m) } });
        using var issue = await client.PostAsJsonAsync($"{Root}/{created.Id()}/issue", new { });
        using var frozen = await client.PutAsJsonAsync($"{Root}/{created.Id()}", new { customer_name = "Too late" });

        var updated = (await update.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        Assert.Equal("Renamed SA", updated.GetProperty("customer_name").GetString());
        Assert.Equal(300m, updated.GetProperty("totals").GetProperty("net").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, issue.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, frozen.StatusCode);
        Assert.Equal("quote_revision_immutable", (await frozen.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Index_FiltersByStatusAndContact_AndIsolatesTenants()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqIndex");
        var other = await factory.SeedCatalogWorldAsync("CpqIndexOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var draft = await client.CreateAsync(Root, Draft(contact));
        var sent = await client.CreateAsync(Root, Draft());
        _ = await foreign.CreateAsync(Root, Draft());
        using var issued = await client.PostAsJsonAsync($"{Root}/{sent.Id()}/issue", new { });

        using var all = await client.GetAtAsync(Root);
        using var drafts = await client.GetAtAsync($"{Root}?status=draft");
        using var byContact = await client.GetAtAsync($"{Root}?contact_id={contact}");
        using var paged = await client.GetAtAsync($"{Root}?per_page=1&page=2");
        using var invalid = await client.GetAtAsync($"{Root}?status=bogus");
        using var show = await foreign.GetAtAsync($"{Root}/{draft.Id()}");

        var everything = (await all.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, issued.StatusCode);
        Assert.Equal(2, everything.GetProperty("total").GetInt32());
        Assert.Equal([draft.Id()], Ids((await drafts.ReadJsonAsync()).GetProperty("data")));
        Assert.Equal([draft.Id()], Ids((await byContact.ReadJsonAsync()).GetProperty("data")));
        var page = (await paged.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((2, 1, 2), (page.GetProperty("total").GetInt32(), page.GetProperty("per_page").GetInt32(), page.GetProperty("current_page").GetInt32()));
        Assert.Equal(HttpStatusCode.OK, invalid.StatusCode);
        Assert.Equal(0, (await invalid.ReadJsonAsync()).GetProperty("data").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);

        static string[] Ids(JsonElement data) => [.. data.GetProperty("items").EnumerateArray().Select(row => row.Id())];
    }

    [Fact]
    public async Task Show_UnknownQuote_IsNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqMissing");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("cpq_quote_not_found", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Reorder_MovesLinesAcrossSections_AndIgnoresUnknownIdentifiers()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqReorder");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.CreateAsync(Root, new
        {
            customer_name = "Acme",
            sections = new[] { new { key = "a", title = "A" }, new { key = "b", title = "B" } },
            lines = new[] { Line(description: "One", section: "a"), Line(description: "Two", section: "a") },
        });
        var sections = created.GetProperty("sections");
        var lines = created.GetProperty("lines");
        var (first, second) = (sections[0].Id(), sections[1].Id());
        var (lineOne, lineTwo) = (lines[0].Id(), lines[1].Id());

        using var reorder = await client.PostAsJsonAsync($"{Root}/{created.Id()}/reorder", new
        {
            section_order = new[] { second, first },
            line_order = new[] { new { id = lineTwo, section_id = second }, new { id = lineOne, section_id = first } },
        });
        using var foreign = await client.PostAsJsonAsync($"{Root}/{created.Id()}/reorder", new
        {
            section_order = new[] { Guid.CreateVersion7() },
            line_order = Array.Empty<object>(),
        });

        var data = (await reorder.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, reorder.StatusCode);
        string[] order = [.. data.GetProperty("sections").EnumerateArray().Select(row => row.Id())];
        Assert.Equal([second, first], order);
        Assert.Equal(second, data.GetProperty("lines").EnumerateArray().Single(row => string.Equals(row.Id(), lineTwo, StringComparison.Ordinal)).GetProperty("section_id").GetString());
        Assert.Equal(HttpStatusCode.OK, foreign.StatusCode);
        string[] unchanged = [.. (await foreign.ReadJsonAsync()).GetProperty("data").GetProperty("sections").EnumerateArray().Select(row => row.Id())];
        Assert.Equal([second, first], unchanged);
    }

    [Fact]
    public async Task Issue_FreezesTheRevision_ReturnsTheLinkAndThePin_AndRefusesAnEmptyQuote()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqIssue");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.CreateAsync(Root, Draft());
        var empty = await client.CreateAsync(Root, new { customer_name = "Nobody" });

        using var issue = await client.PostAsJsonAsync($"{Root}/{created.Id()}/issue", new { use_pin = true, validity_days = 10 });
        using var again = await client.PostAsJsonAsync($"{Root}/{created.Id()}/issue", new { });
        using var none = await client.PostAsJsonAsync($"{Root}/{empty.Id()}/issue", new { });
        using var show = await client.GetAtAsync($"{Root}/{created.Id()}");

        var data = (await issue.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, issue.StatusCode);
        Assert.Equal("sent", data.GetProperty("quote").GetProperty("status").GetString());
        Assert.False(string.IsNullOrEmpty(data.GetProperty("portal_token").GetString()));
        Assert.EndsWith(data.GetProperty("portal_token").GetString(), data.GetProperty("portal_url").GetString(), StringComparison.Ordinal);
        Assert.Matches(@"^\d{6}$", data.GetProperty("pin").GetString());
        Assert.False(string.IsNullOrEmpty(data.GetProperty("quote").GetProperty("snapshot_hash").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("quote_revision_immutable", (await again.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("cpq_quote_without_lines", (await none.ReadJsonAsync()).GetProperty("code").GetString());
        var events = (await show.ReadJsonAsync()).GetProperty("data").GetProperty("audit_events");
        Assert.Contains("sent", events.EnumerateArray().Select(row => row.GetProperty("event").GetString()));
    }

    [Fact]
    public async Task Issue_BelowTheQuoteMargin_WaitsForApproval_AndAManagerApprovesAndIssues()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqApproval");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.CreateAsync(Root, Draft(minMargin: 60m));

        using var issue = await client.PostAsJsonAsync($"{Root}/{created.Id()}/issue", new { });
        using var approve = await client.PostAsJsonAsync($"{Root}/{created.Id()}/approve-and-issue", new { });

        var pending = (await issue.ReadJsonAsync()).GetProperty("data");
        var sent = (await approve.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, issue.StatusCode);
        Assert.Equal("pending_approval", pending.GetProperty("quote").GetProperty("status").GetString());
        Assert.False(pending.TryGetProperty("portal_token", out var token) && token.ValueKind == JsonValueKind.String);
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        Assert.Equal("sent", sent.GetProperty("quote").GetProperty("status").GetString());
        Assert.False(string.IsNullOrEmpty(sent.GetProperty("portal_token").GetString()));
    }

    [Fact]
    public async Task Issue_WithABlockingMarginPolicy_NeedsTheOverrideApproval()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqGuardrail");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync("/api/v1/pricing/margin-policies", new { scope = "GLOBAL", min_margin_percent = 50 });
        var product = await factory.AddProductAsync(world.Tenant, "GRD-" + Guid.NewGuid().ToString("N")[..6], salePrice: 100m);
        var created = await client.CreateAsync(Root, Draft(product: product));

        using var blocked = await client.PostAsJsonAsync($"{Root}/{created.Id()}/issue", new { });
        using var approval = await client.PostAsJsonAsync("/api/v1/pricing/margin-overrides/approve", new { document_type = "cpq_quote", document_id = created.Id(), notes = "Strategic account" });
        using var issued = await client.PostAsJsonAsync($"{Root}/{created.Id()}/issue", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        Assert.Equal("margin_override_required", (await blocked.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Created, approval.StatusCode);
        Assert.Equal(HttpStatusCode.OK, issued.StatusCode);
    }

    [Fact]
    public async Task Compare_ListsWhatChangedBetweenTwoRevisions_AndRefusesUnrelatedQuotes()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqCompare");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await client.CreateAsync(Root, Draft());
        var unrelated = await client.CreateAsync(Root, Draft());
        var second = await SeedRevisionAsync(world.Tenant, Guid.Parse(first.Id()), unitPrice: 120m);

        using var compare = await client.GetAtAsync($"{Root}/{first.Id()}/compare/{second}");
        using var different = await client.GetAtAsync($"{Root}/{first.Id()}/compare/{unrelated.Id()}");
        using var missing = await client.GetAtAsync($"{Root}/{first.Id()}/compare/{Guid.CreateVersion7()}");

        var data = (await compare.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, compare.StatusCode);
        Assert.Equal(first.GetProperty("quote_number").GetString(), data.GetProperty("from").GetString());
        Assert.Equal(1, data.GetProperty("lines").GetProperty("modified").GetArrayLength());
        Assert.Equal(200m, data.GetProperty("totals").GetProperty("net").GetProperty("from").AsDecimal());
        Assert.Equal(240m, data.GetProperty("totals").GetProperty("net").GetProperty("to").AsDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, different.StatusCode);
        Assert.Equal("cpq_compare_different_quotes", (await different.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task ConvertToOrder_CreatesTheOrderOnce_AndRefusesAQuoteThatIsNotAccepted()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqOrder");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var product = await factory.AddProductAsync(world.Tenant, "CPQ-" + Guid.NewGuid().ToString("N")[..6], salePrice: 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await client.CreateAsync(Root, Draft(contact, product));
        var accepted = await client.CreateAsync(Root, Draft(contact, product));
        _ = await client.PostAsJsonAsync($"{Root}/{accepted.Id()}/issue", new { });
        await AcceptAsync(Guid.Parse(accepted.Id()));

        using var early = await client.PostAsJsonAsync($"{Root}/{draft.Id()}/convert-to-order", new { });
        using var first = await client.PostAsJsonAsync($"{Root}/{accepted.Id()}/convert-to-order", new { });
        using var repeat = await client.PostAsJsonAsync($"{Root}/{accepted.Id()}/convert-to-order", new { });
        using var toInvoice = await client.PostAsJsonAsync($"{Root}/{accepted.Id()}/convert-to-invoice", new { });

        var created = (await first.ReadJsonAsync()).GetProperty("data");
        var again = (await repeat.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("cpq_quote_not_accepted", (await early.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.False(string.IsNullOrEmpty(created.GetProperty("order_number").GetString()));
        Assert.Equal(created.GetProperty("sales_order_id").GetString(), again.GetProperty("sales_order_id").GetString());
        Assert.Equal("cpq_already_converted_to_order", (await toInvoice.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task ConvertToOrder_WithoutACustomerRecord_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqNoContact");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accepted = await client.CreateAsync(Root, Draft());
        _ = await client.PostAsJsonAsync($"{Root}/{accepted.Id()}/issue", new { });
        await AcceptAsync(Guid.Parse(accepted.Id()));

        using var response = await client.PostAsJsonAsync($"{Root}/{accepted.Id()}/convert-to-order", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("cpq_quote_without_customer", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task ConvertToInvoice_IssuesTheInvoice_OrADownPaymentInvoice_AndRefusesBadInput()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqInvoice");

        // A quote is in euro unless stated: invoicing it in a franc company would need a rate.
        await factory.UseAccountingCurrencyAsync(world.Tenant, "EUR");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var product = await factory.AddProductAsync(world.Tenant, "CPQ-" + Guid.NewGuid().ToString("N")[..6], salePrice: 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var full = await client.CreateAsync(Root, Draft(contact, product));
        var deposit = await client.CreateAsync(Root, Draft(contact, product));
        foreach (var quote in new[] { full, deposit })
        {
            _ = await client.PostAsJsonAsync($"{Root}/{quote.Id()}/issue", new { });
            await AcceptAsync(Guid.Parse(quote.Id()));
        }

        using var invalid = await client.PostAsJsonAsync($"{Root}/{deposit.Id()}/convert-to-invoice", new { down_payment_percent = 150 });
        using var down = await client.PostAsJsonAsync($"{Root}/{deposit.Id()}/convert-to-invoice", new { down_payment_percent = 30 });
        using var downAgain = await client.PostAsJsonAsync($"{Root}/{deposit.Id()}/convert-to-invoice", new { down_payment_percent = 30 });
        using var invoice = await client.PostAsJsonAsync($"{Root}/{full.Id()}/convert-to-invoice", new { });
        using var order = await client.PostAsJsonAsync($"{Root}/{full.Id()}/convert-to-order", new { });

        var downData = (await down.ReadJsonAsync()).GetProperty("data");
        var invoiceData = (await invoice.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).HasError("down_payment_percent"));
        Assert.Equal(HttpStatusCode.OK, down.StatusCode);
        Assert.True(downData.GetProperty("is_deposit").GetBoolean());
        Assert.Equal(downData.GetProperty("invoice_id").GetString(), (await downAgain.ReadJsonAsync()).GetProperty("data").GetProperty("invoice_id").GetString());
        Assert.Equal(HttpStatusCode.OK, invoice.StatusCode);
        Assert.False(invoiceData.GetProperty("is_deposit").GetBoolean());
        Assert.Equal("cpq_already_converted_to_invoice", (await order.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Document_ServesTheStoredFile_AndAnswers404WhenThereIsNone()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqDocument");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.CreateAsync(Root, Draft());
        var id = Guid.Parse(created.Id());
        await StoreSignedDocumentAsync(id, "%PDF-test"u8.ToArray());

        using var signed = await client.GetAtAsync($"{Root}/{id}/documents/proposal");
        using var certificate = await client.GetAtAsync($"{Root}/{id}/documents/certificate");
        using var unknown = await client.GetAtAsync($"{Root}/{id}/documents/other");
        using var missing = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}/documents/proposal");

        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        Assert.Equal("%PDF-test", await signed.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.NotFound, certificate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task SalesQuoteAccept_AndSalesOrderConfirm_RespectTheMarginGuardrail()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqWiring");
        var customer = await factory.AddContactAsync(world.Tenant, "Acme");
        var product = await factory.AddProductAsync(world.Tenant, "WIR-" + Guid.NewGuid().ToString("N")[..6], salePrice: 100m);
        var quote = await factory.AddQuoteAsync(world.Tenant, customer, product, unitPrice: 100m, cost: 90m);
        // The order line has no cost of its own: its price is close to the product cost of 8
        var order = await factory.AddOrderAsync(world.Tenant, customer, product, unitPrice: 9m);
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Quotes.IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(q => q.Id == quote);
            row.ChangeStatus(Domain.Sales.QuoteStatus.Sent);
            _ = await ctx.SaveChangesAsync();
            return true;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync("/api/v1/pricing/margin-policies", new { scope = "GLOBAL", min_margin_percent = 30 });

        using var acceptBlocked = await client.PostAsJsonAsync($"/api/v1/invoicing/quotes/{quote}/accept", new { });
        using var confirmBlocked = await client.PostAsJsonAsync($"/api/v1/sales/orders/{order}/confirm", new { });
        using var approveQuote = await client.PostAsJsonAsync("/api/v1/pricing/margin-overrides/approve", new { document_type = "sales_quote", document_id = quote });
        using var approveOrder = await client.PostAsJsonAsync("/api/v1/pricing/margin-overrides/approve", new { document_type = "sales_order", document_id = order });
        using var accepted = await client.PostAsJsonAsync($"/api/v1/invoicing/quotes/{quote}/accept", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, acceptBlocked.StatusCode);
        Assert.Equal("margin_override_required", (await acceptBlocked.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, confirmBlocked.StatusCode);
        Assert.Equal("margin_override_required", (await confirmBlocked.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Created, approveQuote.StatusCode);
        Assert.Equal(HttpStatusCode.Created, approveOrder.StatusCode);
        Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);
    }

    private static object Line(string description = "Widget", decimal quantity = 2m, decimal price = 100m, decimal cost = 60m, string? section = null, Guid? product = null) =>
        new
        {
            line_type = "product",
            description,
            quantity,
            unit_price = price,
            unit_cost = cost,
            tax_rate = 8.1m,
            section_key = section,
            product_id = product,
        };

    private static object Draft(Guid? contact = null, Guid? product = null, decimal? minMargin = null) =>
        new
        {
            customer_name = "Acme SA",
            contact_id = contact,
            min_margin_percent = minMargin,
            lines = new[] { Line(product: product) },
        };

    private async Task<Guid> SeedRevisionAsync(Guid tenant, Guid parent, decimal unitPrice) =>
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var source = await ctx.Set<CpqQuote>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(q => q.Id == parent);
            var revision = new CpqQuote(source.QuoteNumber[..^2] + "02", source.NumberPrefix, source.NumberYear, source.NumberSequence);
            revision.AssignTenant(tenant);
            revision.StartRevision(source.Id, source.Id, 2);
            revision.SetHeader(source.ToHeader());
            var origin = await ctx.Set<CpqQuoteLine>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(l => l.QuoteId == parent);
            var line = new CpqQuoteLine(revision.Id, CpqLineTypes.Product, "Widget");
            line.AssignTenant(tenant);
            line.SetOrigin(origin.Id);
            line.SetValues(new CpqQuoteLineValues { Quantity = 2m, UnitPrice = unitPrice, UnitCost = 60m, TaxRate = 8.1m, DiscountPercent = 0m, DiscountFixed = 0m });
            revision.SetTotals(unitPrice * 2m, 0m, unitPrice * 2m, 120m, null);
            _ = ctx.Set<CpqQuote>().Add(revision);
            _ = ctx.Set<CpqQuoteLine>().Add(line);
            _ = await ctx.SaveChangesAsync();
            return revision.Id;
        });

    private Task AcceptAsync(Guid id) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var quote = await ctx.Set<CpqQuote>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(q => q.Id == id);
            quote.Accept(DateTime.UtcNow, customerSelections: null);
            quote.StoreSignedDocument("signed/" + id + ".pdf", new string('a', 64));
            _ = await ctx.SaveChangesAsync();
            return true;
        });

    private async Task StoreSignedDocumentAsync(Guid id, byte[] content)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<IQuoteDocumentStore>();
        var path = $"cpq/{id}/signed.pdf";
        await store.SaveAsync(path, content, CancellationToken.None);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var quote = await ctx.Set<CpqQuote>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(q => q.Id == id);
            quote.Accept(DateTime.UtcNow, customerSelections: null);
            quote.StoreSignedDocument(path, new string('b', 64));
            _ = await ctx.SaveChangesAsync();
            return true;
        });
    }
}
