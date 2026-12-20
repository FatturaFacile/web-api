// <copyright file="IntrastatLinesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The lines of the INTRASTAT declarations, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class IntrastatLinesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Declarations = IntrastatTestSupport.Declarations;

    /// <summary>A line is added, numbered in its section, changed and deleted, and the sections add up.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Line_IsAddedNumberedChangedAndDeleted()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatLineCrud");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var declaration = await client.CreateDeclarationAsync();

        using var first = await client.PostJsonAsync($"{Declarations}/{declaration}/lines", new
        {
            section = 1,
            partner_country_code = "DE",
            partner_vat_number = "DE123456789",
            amount_eur = 1500,
            amount_currency = 1600,
            transaction_nature_a = "1",
            transaction_nature_b = "1",
            cn8_code = "84713000",
            net_mass_kg = 12,
            supplementary_units = 3,
            statistical_value_eur = 1500,
            delivery_terms = "DAP",
            transport_mode = "3",
            goods_country_code = "DE",
            origin_country_code = "CN",
            province_code = "MI",
            is_cancellation = false,
        });
        var line = await first.IntrastatDataAsync(HttpStatusCode.Created);
        var lineId = line.Id();
        var second = await client.CreateLineAsync(declaration, b => b["amount_eur"] = 500);
        var service = await client.CreateLineAsync(declaration, b =>
        {
            b["section"] = 3;
            b["service_code"] = "620100";
            b["supply_mode"] = "I";
            b["payment_method"] = "A";
            b["payment_country_code"] = "DE";
            b["invoice_number"] = "INV-1";
            b["invoice_date"] = "2026-03-10";
            b["amount_eur"] = 250;
        });
        var correction = await client.CreateLineAsync(declaration, b =>
        {
            b["section"] = 2;
            b["sign"] = "-";
            b["amount_eur"] = 100;
            b["corrected_month"] = 2;
            b["corrected_year"] = 2026;
            b["corrected_customs_section"] = "123";
            b["corrected_protocol_year"] = 2026;
            b["corrected_protocol_number"] = "45";
            b["corrected_line_number"] = 3;
            b["corrected_quarter"] = 1;
        });

        using var changed = await client.PutJsonAsync($"{Declarations}/{declaration}/lines/{lineId}", new { amount_eur = 1800, net_mass_kg = (int?)null, province_code = "RM", is_cancellation = true });
        using var shown = await client.GetAtAsync($"{Declarations}/{declaration}");
        using var deleted = await client.DeleteAtAsync($"{Declarations}/{declaration}/lines/{second}");
        using var deletedAgain = await client.DeleteAtAsync($"{Declarations}/{declaration}/lines/{second}");
        using var afterwards = await client.GetAtAsync($"{Declarations}/{declaration}");

        Assert.Equal(1, line.GetProperty("line_number").GetInt32());
        Assert.Equal("DE123456789", line.GetProperty("partner_vat_number").GetString());
        Assert.Equal(1500, line.GetProperty("amount_eur").GetInt64());
        Assert.Equal("84713000", line.GetProperty("cn8_code").GetString());
        Assert.Equal(0, line.GetProperty("source_documents").GetArrayLength());
        var updated = await changed.IntrastatDataAsync();
        Assert.Equal(1800, updated.GetProperty("amount_eur").GetInt64());
        Assert.Equal(JsonValueKind.Null, updated.GetProperty("net_mass_kg").ValueKind);
        Assert.Equal("RM", updated.GetProperty("province_code").GetString());
        Assert.True(updated.GetProperty("is_cancellation").GetBoolean());
        Assert.Equal("DE", updated.GetProperty("partner_country_code").GetString());
        var all = await shown.IntrastatDataAsync();
        var lines = all.GetProperty("lines").EnumerateArray().ToList();
        Assert.Equal(4, lines.Count);
        Assert.Equal([1, 2, 1, 1], new[] { 0, 1, 3, 2 }.Select(i => lines[i].GetProperty("line_number").GetInt32()));
        Assert.Equal([1, 1, 2, 3], lines.Select(l => l.GetProperty("section").GetInt32()));
        Assert.Equal(service, lines[3].Id());
        Assert.Equal(correction, lines[2].Id());
        var totals = all.GetProperty("sections").EnumerateArray().ToList();
        Assert.Equal(2, totals[0].GetProperty("count").GetInt32());
        Assert.Equal(2300, totals[0].GetProperty("total_eur").GetInt64());
        Assert.Equal(-100, totals[1].GetProperty("total_eur").GetInt64());
        Assert.Equal(250, totals[2].GetProperty("total_eur").GetInt64());
        Assert.Equal(0, totals[3].GetProperty("count").GetInt32());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal("intrastat_line_not_found", (await deletedAgain.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(3, (await afterwards.IntrastatDataAsync()).GetProperty("lines").GetArrayLength());
    }

    /// <summary>A change to the lines of a validated declaration puts it back to draft.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Line_ReopensAValidatedDeclaration()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatLineReopen");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var added = await factory.AddDeclarationRowAsync(world.Tenant, d => (d.Status, d.ValidatedAt) = (IntrastatDeclarationStatuses.Validated, DateTime.UtcNow));
        var changed = await factory.AddDeclarationRowAsync(world.Tenant, d => (d.Status, d.ValidatedAt, d.ReferenceNumber) = (IntrastatDeclarationStatuses.Validated, DateTime.UtcNow, 2));
        var removed = await factory.AddDeclarationRowAsync(world.Tenant, d => (d.Status, d.ValidatedAt, d.ReferenceNumber) = (IntrastatDeclarationStatuses.Validated, DateTime.UtcNow, 3));
        var changedLine = await factory.AddLineRowAsync(world.Tenant, changed);
        var removedLine = await factory.AddLineRowAsync(world.Tenant, removed);

        using var add = await client.PostJsonAsync($"{Declarations}/{added}/lines", new { section = 1, amount_eur = 10 });
        using var change = await client.PutJsonAsync($"{Declarations}/{changed}/lines/{changedLine}", new { amount_eur = 20 });
        using var remove = await client.DeleteAtAsync($"{Declarations}/{removed}/lines/{removedLine}");

        Assert.Equal(HttpStatusCode.Created, add.StatusCode);
        Assert.Equal(HttpStatusCode.OK, change.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, remove.StatusCode);
        var rows = await factory.ReadDeclarationRowsAsync(world.Tenant);
        Assert.All(rows, r => Assert.Equal(IntrastatDeclarationStatuses.Draft, r.Status));
        Assert.All(rows, r => Assert.Null(r.ValidatedAt));
    }

    /// <summary>The fields of a line are validated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Line_ValidatesTheBody()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatLineInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var declaration = await client.CreateDeclarationAsync();
        var line = await client.CreateLineAsync(declaration);
        var lines = $"{Declarations}/{declaration}/lines";

        using var empty = await client.PostJsonAsync(lines, new { });
        using var nullSection = await client.PostJsonAsync(lines, new { section = (int?)null });
        using var outOfRange = await client.PostJsonAsync(lines, new { section = 5 });
        using var lower = await client.PostJsonAsync(lines, new { section = 0 });
        using var invalid = await client.PostJsonAsync(lines, new
        {
            section = 1,
            partner_country_code = "de",
            partner_vat_number = "de-1",
            amount_eur = -1,
            amount_currency = 10_000_000_000_000,
            transaction_nature_a = "Z",
            transaction_nature_b = "12",
            cn8_code = "1234",
            net_mass_kg = 10_000_000_000,
            supplementary_units = 1.5,
            statistical_value_eur = -5,
            delivery_terms = "XXX",
            transport_mode = "6",
            goods_country_code = "DEU",
            origin_country_code = "1",
            province_code = "mi",
            invoice_number = "0123456789012345",
            invoice_date = "not a date",
            service_code = "12",
            supply_mode = "X",
            payment_method = "Z",
            payment_country_code = "D",
            corrected_month = 13,
            corrected_quarter = 5,
            corrected_year = 1999,
            sign = "*",
            corrected_customs_section = "1234567",
            corrected_protocol_year = 2100,
            corrected_protocol_number = "abc",
            corrected_line_number = 0,
            is_cancellation = "maybe",
        });
        using var lowerBounds = await client.PostJsonAsync(lines, new { section = 1, corrected_year = 2100, corrected_line_number = 100_000, invoice_number = "bad\u0001", amount_eur = 10_000_000_000_001 });
        using var sectionChange = await client.PutJsonAsync($"{lines}/{line}", new { section = 2 });
        using var nullChange = await client.PutJsonAsync($"{lines}/{line}", new { section = (int?)null, amount_eur = (int?)null, is_cancellation = (bool?)null });
        using var typed = await client.PutJsonAsync($"{lines}/{line}", new { amount_eur = "many", cn8_code = 1, invoice_date = 5, is_cancellation = new { } });
        using var unknownDeclaration = await client.PostJsonAsync($"{Declarations}/{Guid.NewGuid()}/lines", new { section = 1 });
        using var unknownLine = await client.PutJsonAsync($"{lines}/{Guid.NewGuid()}", new { amount_eur = 1 });

        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("section"));
        Assert.True((await nullSection.ReadJsonAsync()).HasError("section"));
        Assert.True((await outOfRange.ReadJsonAsync()).HasError("section"));
        Assert.True((await lower.ReadJsonAsync()).HasError("section"));
        var invalidBody = await invalid.ReadJsonAsync();
        foreach (var field in new[]
        {
            "partner_country_code", "partner_vat_number", "amount_eur", "amount_currency", "transaction_nature_a", "transaction_nature_b", "cn8_code",
            "net_mass_kg", "supplementary_units", "statistical_value_eur", "delivery_terms", "transport_mode", "goods_country_code", "origin_country_code",
            "province_code", "invoice_number", "invoice_date", "service_code", "supply_mode", "payment_method", "payment_country_code", "corrected_month",
            "corrected_quarter", "corrected_year", "sign", "corrected_customs_section", "corrected_protocol_year", "corrected_protocol_number",
            "corrected_line_number", "is_cancellation",
        })
        {
            Assert.True(invalidBody.HasError(field), field);
        }

        var boundsBody = await lowerBounds.ReadJsonAsync();
        Assert.True(boundsBody.HasError("corrected_year") && boundsBody.HasError("corrected_line_number") && boundsBody.HasError("invoice_number") && boundsBody.HasError("amount_eur"));
        Assert.True((await sectionChange.ReadJsonAsync()).HasError("section"));
        var nullBody = await nullChange.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullChange.StatusCode);
        Assert.True(nullBody.HasError("is_cancellation"));
        var typedBody = await typed.ReadJsonAsync();
        Assert.True(typedBody.HasError("amount_eur") && typedBody.HasError("cn8_code") && typedBody.HasError("invoice_date") && typedBody.HasError("is_cancellation"));
        Assert.Equal(HttpStatusCode.NotFound, unknownDeclaration.StatusCode);
        Assert.Equal("intrastat_declaration_not_found", (await unknownDeclaration.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknownLine.StatusCode);
    }

    /// <summary>The lines of a submitted declaration cannot be changed, and a line is found only in its own declaration.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Line_RespectsTheDeclaration()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatLineLocked");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var submitted = await factory.AddDeclarationRowAsync(world.Tenant, d => d.Status = IntrastatDeclarationStatuses.Submitted);
        var submittedLine = await factory.AddLineRowAsync(world.Tenant, submitted);
        var open = await client.CreateDeclarationAsync();
        var openLine = await client.CreateLineAsync(open);

        using var add = await client.PostJsonAsync($"{Declarations}/{submitted}/lines", new { section = 1 });
        using var change = await client.PutJsonAsync($"{Declarations}/{submitted}/lines/{submittedLine}", new { amount_eur = 5 });
        using var remove = await client.DeleteAtAsync($"{Declarations}/{submitted}/lines/{submittedLine}");
        using var foreignLine = await client.PutJsonAsync($"{Declarations}/{open}/lines/{submittedLine}", new { amount_eur = 5 });
        using var foreignDelete = await client.DeleteAtAsync($"{Declarations}/{open}/lines/{submittedLine}");
        using var ownLine = await client.DeleteAtAsync($"{Declarations}/{open}/lines/{openLine}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, add.StatusCode);
        Assert.Equal("intrastat_declaration_locked", (await add.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, change.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, remove.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignLine.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, ownLine.StatusCode);
    }

    /// <summary>The routes need a session and write access, and the lines of another company are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lines_AreProtected()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatLineAccess");
        var foreign = await factory.AddDeclarationRowAsync(world.Foreign);
        var foreignLine = await factory.AddLineRowAsync(world.Foreign, foreign);
        var own = await factory.AddDeclarationRowAsync(world.Tenant);
        var ownLine = await factory.AddLineRowAsync(world.Tenant, own);
        var deniedEmail = await factory.AddIntrastatDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unauthenticated = await anonymous.PostJsonAsync($"{Declarations}/{own}/lines", new { section = 1 });
        using var forbidden = await denied.PostJsonAsync($"{Declarations}/{own}/lines", new { section = 1 });
        using var readOnlyAdd = await reader.PostJsonAsync($"{Declarations}/{own}/lines", new { section = 1 });
        using var readOnlyChange = await reader.PutJsonAsync($"{Declarations}/{own}/lines/{ownLine}", new { amount_eur = 1 });
        using var readOnlyDelete = await reader.DeleteAtAsync($"{Declarations}/{own}/lines/{ownLine}");
        using var otherAdd = await owner.PostJsonAsync($"{Declarations}/{foreign}/lines", new { section = 1 });
        using var otherChange = await owner.PutJsonAsync($"{Declarations}/{foreign}/lines/{foreignLine}", new { amount_eur = 1 });
        using var otherDelete = await owner.DeleteAtAsync($"{Declarations}/{foreign}/lines/{foreignLine}");

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyAdd.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyChange.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherAdd.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherChange.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherDelete.StatusCode);
    }
}
