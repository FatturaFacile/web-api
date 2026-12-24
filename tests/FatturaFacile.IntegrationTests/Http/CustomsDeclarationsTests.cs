// <copyright file="CustomsDeclarationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The drafting of customs declarations, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CustomsDeclarationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Declarations = CustomsTestSupport.Root + "/declarations";

    /// <summary>A draft is created, numbered, totalled, listed, changed and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Declaration_LivesAsADraft()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsDrafts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostJsonAsync(Declarations, CustomsTestSupport.ImportBody(world.Customer));
        var draft = await created.DataAsync(HttpStatusCode.Created);
        var id = CustomsTestSupport.Id(draft);
        using var shown = await client.GetAtAsync($"{Declarations}/{id}");
        using var listed = await client.GetAtAsync(Declarations + "?declaration_type=import&status=draft&customs_regime=edec");
        using var updated = await client.PutJsonAsync($"{Declarations}/{id}", new { trader_reference = "REF-1", items = new[] { CustomsTestSupport.Line("Nuts"), CustomsTestSupport.Line("Bolts") } });
        using var retyped = await client.PutJsonAsync($"{Declarations}/{id}", new { declaration_type = "export" });
        using var deleted = await client.DeleteAtAsync($"{Declarations}/{id}");
        using var gone = await client.GetAtAsync($"{Declarations}/{id}");

        Assert.StartsWith("CUS-", draft.GetProperty("trader_declaration_number").GetString(), StringComparison.Ordinal);
        Assert.Equal("draft", draft.GetProperty("workflow_stage").GetString());
        Assert.Equal(12.5m, draft.GetProperty("total_gross_mass").GetDecimal());
        Assert.Equal(1, (await shown.DataAsync()).GetProperty("items").GetArrayLength());
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        var changed = await updated.DataAsync();
        Assert.Equal(25m, changed.GetProperty("total_gross_mass").GetDecimal());
        Assert.Equal(4, changed.GetProperty("total_packages").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, retyped.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>A complete declaration passes the schema; a bare one lists what is missing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Validate_ChecksSettingsFieldsCodesAndSchema()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsValidate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var bare = await client.PostJsonAsync(Declarations, new { declaration_type = "import" });
        var bareId = CustomsTestSupport.Id(await bare.DataAsync(HttpStatusCode.Created));
        using var created = await client.PostJsonAsync(Declarations, CustomsTestSupport.ImportBody(world.Customer));
        var id = CustomsTestSupport.Id(await created.DataAsync(HttpStatusCode.Created));

        using var missing = await client.PostAtAsync($"{Declarations}/{bareId}/validate");
        using var saved = await client.PutJsonAsync(CustomsTestSupport.Root + "/settings", new
        {
            trader_identification_number = "CHE123456789",
            declarant_number = 1,
            declarant_name = "Spedizioni SA",
            declarant_street = "Via Dogana 1",
            declarant_postal_code = "6830",
            declarant_city = "Chiasso",
            declarant_country = "CH",
        });
        using var valid = await client.PostAtAsync($"{Declarations}/{id}/validate");
        using var wrongCountry = await client.PostJsonAsync(CustomsTestSupport.Root + "/master-data/countries", new { code = "CH" });
        using var again = await client.PostAtAsync($"{Declarations}/{id}/validate");

        var errors = (await missing.DataAsync()).GetProperty("errors").EnumerateArray().Select(e => e.GetProperty("field").GetString()).ToList();
        Assert.Contains("consignee_contact_id", errors);
        Assert.Contains("items", errors);
        Assert.Contains("settings", errors);
        var outcome = await valid.DataAsync();
        Assert.Empty(outcome.GetProperty("errors").EnumerateArray().Select(e => e.GetRawText()));
        Assert.Equal("validated", outcome.GetProperty("status").GetString());
        Assert.Equal("draft", (await again.DataAsync()).GetProperty("status").GetString());
    }

    /// <summary>Lines used before are listed and can be copied without their masses.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TariffHistory_GroupsLinesAndCopiesThem()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsHistory");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var first = await client.PostJsonAsync(Declarations, CustomsTestSupport.ImportBody(world.Customer));
        _ = await first.DataAsync(HttpStatusCode.Created);
        using var second = await client.PostJsonAsync(Declarations, CustomsTestSupport.ImportBody(world.Customer));
        var id = CustomsTestSupport.Id(await second.DataAsync(HttpStatusCode.Created));

        using var history = await client.GetAtAsync($"{CustomsTestSupport.Root}/tariff-history?search=screw&commodity_code=7318&origin_country=IT&consignee_contact_id={world.Customer}");
        var line = (await history.DataAsync())[0];
        using var reused = await client.PostAtAsync($"{Declarations}/{id}/items/reuse/{line.GetProperty("last_item_id").GetGuid()}");
        using var unknown = await client.PostAtAsync($"{Declarations}/{id}/items/reuse/{Guid.NewGuid()}");

        Assert.Equal(2, line.GetProperty("times_used").GetInt32());
        var copy = (await reused.DataAsync()).GetProperty("items")[1];
        Assert.Equal(2, copy.GetProperty("line_number").GetInt32());
        Assert.Equal(0m, copy.GetProperty("gross_mass").GetDecimal());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>A delivery note becomes a draft with one line for each shipped row.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DeliveryNote_BecomesADraft()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsFromNote");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var noteId = await factory.InGlobalScopeAsync(async ctx =>
        {
            var note = new DeliveryNote(world.Customer, "DDT-7", new DateOnly(2026, 3, 1));
            note.AssignTenant(world.Tenant);
            ctx.Add(note);
            var item = new DeliveryNoteItem(note.Id, "Hinges", 3m, 2m, 8.1m);
            item.AssignTenant(world.Tenant);
            ctx.Add(item);
            _ = await ctx.SaveChangesAsync();
            return note.Id;
        });

        using var created = await client.PostJsonAsync(Declarations + "/from-delivery-note", new { declaration_type = "export", delivery_note_id = noteId });
        var draft = await created.DataAsync(HttpStatusCode.Created);

        Assert.Equal("DDT-7", draft.GetProperty("trader_reference").GetString());
        Assert.Equal(world.Customer, draft.GetProperty("consignee_contact_id").GetGuid());
        Assert.Equal("Hinges", draft.GetProperty("items")[0].GetProperty("description").GetString());
    }

    /// <summary>Wrong bodies and references of another company are refused, and members without the module are denied.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Declaration_IsGuarded()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsGuard");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "CustomsDenied", TenantRoles.Member, "deny:customs");
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);

        using var invalid = await client.PostJsonAsync(Declarations, new
        {
            declaration_type = "teleport",
            incoterms = "XXX",
            dispatch_country = "it",
            items = new[] { new { gross_mass = -1, produced_documents = new[] { new { issue_date = "15.01.2026" } } } },
        });
        using var foreign = await client.PostJsonAsync(Declarations, new { declaration_type = "export", consignee_contact_id = Guid.NewGuid() });
        using var dossier = await client.PostJsonAsync(Declarations, new { declaration_type = "export", dossier_id = Guid.NewGuid() });
        using var noNote = await client.PostJsonAsync(Declarations + "/from-delivery-note", new { declaration_type = "export", delivery_note_id = Guid.NewGuid() });
        using var emptyNote = await client.PostJsonAsync(Declarations + "/from-delivery-note", new { });
        using var forbidden = await denied.GetAtAsync(Declarations);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, dossier.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noNote.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyNote.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }
}
