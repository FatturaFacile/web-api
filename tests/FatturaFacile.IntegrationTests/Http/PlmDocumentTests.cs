// <copyright file="PlmDocumentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The technical document vault and the CAD imports of PLM.</summary>
/// <param name="factory">The API host.</param>
public sealed class PlmDocumentTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Items = "/api/v1/manufacturing/items";
    private const string Plm = "/api/v1/plm";
    private const string Documents = "/api/v1/plm/documents";
    private const string Imports = "/api/v1/plm/cad-imports";
    private const string Revisions = "/api/v1/plm/revisions";

    [Fact]
    public async Task Documents_AreVersionedApprovedAndGateTheRelease()
    {
        var world = await factory.SeedPurchasesWorldAsync("PlmVault");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var item = (await Create(client, Items, new { item_code = "VA-1", name = "VA-1", item_type = "finished_good" })).Id();
        var revision = (await Create(client, Revisions, new { mfg_item_id = item, revision = "A" })).Id();
        var next = (await Create(client, Revisions, new { mfg_item_id = item, revision = "B" })).Id();

        using var emptyForm = Form([], file: null);
        using var empty = await client.PostAsync(Documents, emptyForm);
        using var badTypeForm = Form(Fields(item, "BAD", revision), File("a.exe", "x"));
        using var badType = await client.PostAsync(Documents, badTypeForm);
        using var form = Form(Fields(item, "DRW-1", revision), File("../up/a b.pdf", "one"));
        using var created = await client.PostAsync(Documents, form);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();
        var url = $"{Documents}/{id}";
        using var takenForm = Form(Fields(item, "DRW-1", revision), File("b.pdf", "two"));
        using var taken = await client.PostAsync(Documents, takenForm);

        using var release = await client.PostAsync($"{Revisions}/{revision}/release", content: null);
        using var early = await client.PostAsJsonAsync($"{url}/decide", new { decision = "approve" });
        using var submit = await client.PostAsync($"{url}/submit", content: null);
        using var submitAgain = await client.PostAsync($"{url}/submit", content: null);
        using var lockedForm = Form([], File("c.pdf", "three"));
        using var locked = await client.PostAsync($"{url}/versions", lockedForm);
        using var silentReject = await client.PostAsJsonAsync($"{url}/decide", new { decision = "reject" });
        using var reject = await client.PostAsJsonAsync($"{url}/decide", new { decision = "reject", comment = "No" });
        using var sameForm = Form([], File("same.pdf", "one"));
        using var same = await client.PostAsync($"{url}/versions", sameForm);
        using var secondForm = Form(new() { ["change_note"] = "Second" }, File("a2.pdf", "four"));
        using var second = await client.PostAsync($"{url}/versions", secondForm);
        using var changed = await client.PutAsJsonAsync(url, new { title = "Renamed", category = "datasheet", description = "D" });
        using var prohibited = await client.PutAsJsonAsync(url, new { code = "X", title = (string?)null });
        using var resubmit = await client.PostAsync($"{url}/submit", content: null);
        using var approve = await client.PostAsJsonAsync($"{url}/decide", new { decision = "approve" });
        using var deleteApproved = await client.DeleteAsync(new Uri(url, UriKind.Relative));
        using var shown = await client.GetAtAsync(url);
        using var download = await client.GetAtAsync($"{url}/versions/1/download");
        using var preview = await client.GetAtAsync($"{url}/versions/2/download?inline=1");
        using var noVersion = await client.GetAtAsync($"{url}/versions/9/download");
        using var list = await client.GetAtAsync($"{Documents}?mfg_item_id={item}&revision_id={revision}&category=datasheet&status=approved&search=drw");
        using var badFilter = await client.GetAtAsync($"{Documents}?status=x&category=x&mfg_item_id=x");

        using var copyForm = Form(Fields(item, "DRW-2", next), File("d.pdf", "five"));
        using var copy = await client.PostAsync(Documents, copyForm);
        var copyId = (await copy.ReadJsonAsync()).GetProperty("data").Id();
        using var compare = await client.GetAtAsync($"{Plm}/documents-compare?from_revision_id={revision}&to_revision_id={next}");
        using var compareNothing = await client.GetAtAsync($"{Plm}/documents-compare");
        using var compareUnknown = await client.GetAtAsync($"{Plm}/documents-compare?from_revision_id={revision}&to_revision_id={Guid.NewGuid()}");
        using var obsoleteDraft = await client.PostAsync($"{Documents}/{copyId}/obsolete", content: null);
        using var deleted = await client.DeleteAsync(new Uri($"{Documents}/{copyId}", UriKind.Relative));
        using var gone = await client.GetAtAsync($"{Documents}/{copyId}");
        using var released = await client.PostAsync($"{Revisions}/{revision}/release", content: null);
        using var frozen = await client.PutAsJsonAsync(url, new { title = "No" });
        using var frozenForm = Form(Fields(item, "DRW-3", revision), File("e.pdf", "six"));
        using var frozenCreate = await client.PostAsync(Documents, frozenForm);
        using var obsolete = await client.PostAsync($"{url}/obsolete", content: null);
        using var afterObsolete = await client.PostAsync($"{url}/submit", content: null);

        Assert.All(
            [empty, badType, taken, release, early, submitAgain, locked, silentReject, same, prohibited, deleteApproved, badFilter, compareNothing, obsoleteDraft, frozen, frozenCreate, afterObsolete],
            r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.All([submit, reject, changed, resubmit, approve, shown, download, preview, list, compare, released, obsolete], r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.All([noVersion, compareUnknown, gone], r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        var data = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("approved", data.GetProperty("status").GetString());
        Assert.Equal(2, data.GetProperty("versions").GetArrayLength());
        Assert.Equal("a2.pdf", data.GetProperty("versions")[0].GetProperty("file_name").GetString());
        Assert.False(data.GetProperty("versions")[0].TryGetProperty("storage_path", out _));
        Assert.True(data.GetProperty("audit_trail").GetArrayLength() > 5);
        Assert.Equal("one", await download.Content.ReadAsStringAsync());
        Assert.Equal("attachment", download.Content.Headers.ContentDisposition?.DispositionType);
        Assert.Equal("inline", preview.Content.Headers.ContentDisposition?.DispositionType);
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var comparison = (await compare.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("DRW-2", comparison.GetProperty("added")[0].GetProperty("code").GetString());
        Assert.Equal("DRW-1", comparison.GetProperty("removed")[0].GetProperty("code").GetString());
    }

    [Fact]
    public async Task Approval_IsReservedToTechnicalStaff()
    {
        var world = await factory.SeedPurchasesWorldAsync("PlmVaultRoles");
        var (_, sales) = await factory.AddMemberAsync(world.Tenant, "plm-writer", TenantRoles.Member, "plm.write");
        using var client = await factory.CreateBearerClientAsync(sales);

        using var decide = await client.PostAsJsonAsync($"{Documents}/{Guid.NewGuid()}/decide", new { decision = "approve" });
        using var obsolete = await client.PostAsync($"{Documents}/{Guid.NewGuid()}/obsolete", content: null);

        Assert.All([decide, obsolete], r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
    }

    [Fact]
    public async Task CadImports_CreateItemsCompareAndCommit()
    {
        var world = await factory.SeedPurchasesWorldAsync("PlmCad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const string Csv = "item_code;name;quantity;unit_cost;level\nCAD-P1;Plate;2;3.5;1\nCAD-P1;Plate;1;3.5;1\nCAD-P2;Screw;4;0.1;2";

        using var empty = await client.PostAsJsonAsync(Imports, new { });
        using var noPayload = await client.PostAsJsonAsync(Imports, new { cad_source_system = "Creo", product_code = "CAD-F" });
        using var badXml = await client.PostAsJsonAsync(Imports, new { cad_source_system = "Creo", product_code = "CAD-F", raw_payload = "<!DOCTYPE x [<!ENTITY a \"b\">]><bom/>" });
        using var badPart = await client.PostAsJsonAsync(Imports, new { cad_source_system = "Creo", product_code = "CAD-F", parts = new[] { new { item_code = "A", quantity = 0 } } });
        var parsed = await Create(client, Imports, new { cad_source_system = "SolidWorks", product_code = "CAD-F", raw_payload = Csv });
        var id = parsed.Id();
        using var commit = await client.PostAsync($"{Imports}/{id}/commit", content: null);
        using var commitAgain = await client.PostAsync($"{Imports}/{id}/commit", content: null);
        var replaced = await Create(client, Imports, new
        {
            cad_source_system = "Inventor",
            product_code = "CAD-F",
            commit_to_mbom = true,
            parts = new[] { new { item_code = "CAD-P1", quantity = 5 } },
        });
        var skipped = await Create(client, Imports, new
        {
            cad_source_system = "NX",
            product_code = "CAD-NONE",
            auto_create_missing_parts = false,
            parts = new[] { new { item_code = "CAD-UNKNOWN", quantity = 1 } },
        });
        using var nothing = await client.PostAsync($"{Imports}/{skipped.Id()}/commit", content: null);
        using var shown = await client.GetAtAsync($"{Imports}/{id}");
        using var list = await client.GetAtAsync(Imports);
        using var missing = await client.GetAtAsync($"{Imports}/{Guid.NewGuid()}");

        Assert.All([empty, noPayload, badXml, badPart, commitAgain, nothing], r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.All([commit, shown, list], r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("Parsed", parsed.GetProperty("status").GetString());
        Assert.Equal(3, parsed.GetProperty("new_parts_to_create_count").GetInt32());
        Assert.Equal("Committed", replaced.GetProperty("status").GetString());
        Assert.Equal((await commit.ReadJsonAsync()).GetProperty("data").GetProperty("target_mbom_id").GetString(), replaced.GetProperty("target_mbom_id").GetString());
        Assert.Equal(1, skipped.GetProperty("validation_warnings_json").GetArrayLength());
        Assert.Equal(3, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    private static Dictionary<string, string> Fields(string item, string code, string revision) => new()
    {
        ["mfg_item_id"] = item,
        ["revision_id"] = revision,
        ["code"] = code,
        ["title"] = "Drawing",
        ["category"] = "drawing",
    };

    private static (string Name, string Content) File(string name, string content) => (name, content);

    private static MultipartFormDataContent Form(Dictionary<string, string> fields, (string Name, string Content)? file)
    {
        var form = new MultipartFormDataContent();
        foreach (var (key, value) in fields)
        {
            form.Add(new StringContent(value), key);
        }

        if (file is { } sent)
        {
            var content = new ByteArrayContent(Encoding.UTF8.GetBytes(sent.Content));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            form.Add(content, "file", sent.Name);
        }

        return form;
    }

    private static async Task<JsonElement> Create(HttpClient client, string url, object body)
    {
        using var response = await client.PostAsJsonAsync(url, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
