// <copyright file="HumanResourcesPayslipTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Fonts.Standard14Fonts;
using UglyToad.PdfPig.Writer;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Payslip batches, delivered documents, change requests and self-service over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesPayslipTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Hcm = "/api/v1/hcm";
    private const string Batches = Hcm + "/payslip-batches";
    private const string Split = Batches + "/split-and-publish";
    private const string Ahv = "756.9217.0769.85";
    private const string TaxCode = "RSSMRA85T10A562S";

    /// <summary>A payroll PDF is split, the rest assigned by hand, and the access of the employee is proven.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Payslips_AreSplit_Delivered_AndProven()
    {
        var world = await factory.SeedPurchasesWorldAsync("HcmPayslips");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var ada = await HireAsync(owner, world.MemberEmail, "ada@example.test");
        using var identified = await owner.PutAsJsonAsync($"{Hcm}/employees/{ada}", new { italian_codice_fiscale = TaxCode });
        var leo = (await owner.CreateAsync($"{Hcm}/employees", new { first_name = "Leo", last_name = "Bianchi", work_email = "leo@example.test", swiss_ahv_number = Ahv })).Id();
        var pdf = Pdf($"Cedolino {TaxCode}", "pagina 2", $"Lohnabrechnung {Ahv}", "unknown person", $"{TaxCode} {Ahv}");

        using var missing = await owner.PostAsync(Uri(Split), new MultipartFormDataContent { { new StringContent("x"), "document_type" } });
        using var text = await UploadAsync(owner, "plain"u8.ToArray());
        using var broken = await UploadAsync(owner, "%PDF-1.7 broken"u8.ToArray());
        using var badFields = await UploadAsync(owner, pdf, ("period_month", "13"), ("period_year", "abc"), ("legal_entity_id", Guid.NewGuid().ToString()));
        using var forbidden = await UploadAsync(reader, pdf);
        using var published = await UploadAsync(owner, pdf, ("period_year", "2026"), ("period_month", "3"));
        var batch = (await published.ReadJsonAsync()).GetProperty("data");
        var item = $"{Batches}/{batch.Id()}";

        Assert.Equal(HttpStatusCode.OK, identified.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, text.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, broken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFields.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Created, published.StatusCode);
        Assert.Equal("partial_review_required", batch.GetProperty("status").GetString());
        Assert.Equal(3, batch.GetProperty("matched_pages").GetInt32());
        Assert.Equal(2, batch.GetProperty("unmatched_pages").GetInt32());
        Assert.Equal(2, batch.GetProperty("deliveries").GetArrayLength());

        var mine = (await (await member.GetAtAsync($"{Hcm}/me/documents")).ReadJsonAsync()).GetProperty("data");
        var delivery = $"{Hcm}/documents/{mine[0].Id()}";
        var other = batch.GetProperty("deliveries").EnumerateArray().Single(x => string.Equals(x.GetProperty("employee_id").GetString(), leo, StringComparison.Ordinal));
        using var viewedByHr = await owner.GetAtAsync($"{delivery}/view");
        using var viewed = await member.GetAtAsync($"{delivery}/view");
        using var downloaded = await member.GetAtAsync($"{delivery}/download");
        using var downloadedAgain = await member.GetAtAsync($"{delivery}/download");
        using var notMine = await member.GetAtAsync($"{Hcm}/documents/{other.Id()}/download");
        using var notAllowed = await reader.GetAtAsync($"{Hcm}/documents/{other.Id()}/view");
        using var unknown = await owner.GetAtAsync($"{Hcm}/documents/{Guid.NewGuid()}/view");
        using var proof = await owner.GetAtAsync($"{delivery}/delivery-proof");
        using var hiddenProof = await reader.GetAtAsync($"{delivery}/delivery-proof");

        Assert.Equal(1, mine.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, viewedByHr.StatusCode);
        Assert.Equal(HttpStatusCode.OK, viewed.StatusCode);
        Assert.Equal("application/pdf", downloaded.Content.Headers.ContentType?.MediaType);
        using (var own = PdfDocument.Open(await downloaded.Content.ReadAsByteArrayAsync()))
        {
            Assert.Equal(2, own.NumberOfPages);
            Assert.DoesNotContain(own.GetPages(), x => x.Text.Contains("756", StringComparison.Ordinal));
        }

        Assert.Equal(HttpStatusCode.OK, downloadedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notMine.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notAllowed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        var evidence = (await proof.ReadJsonAsync()).GetProperty("data");
        Assert.NotEqual(JsonValueKind.Null, evidence.GetProperty("delivery").GetProperty("viewed_at").ValueKind);
        Assert.Equal(5, evidence.GetProperty("access_logs").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, hiddenProof.StatusCode);

        using var listed = await owner.GetAtAsync(Batches);
        using var listDenied = await reader.GetAtAsync(Batches);
        using var shown = await owner.GetAtAsync(item);
        using var absent = await owner.GetAtAsync($"{Batches}/{Guid.NewGuid()}");
        using var empty = await owner.PostAsJsonAsync($"{item}/assign-unmatched", new { });
        using var stranger = await owner.PostAsJsonAsync($"{item}/assign-unmatched", new { employee_id = Guid.NewGuid(), page = 4 });
        using var delivered = await owner.PostAsJsonAsync($"{item}/assign-unmatched", new { employee_id = leo, page = 1 });
        using var fourth = await owner.PostAsJsonAsync($"{item}/assign-unmatched", new { employee_id = leo, page = 4 });
        using var fifth = await owner.PostAsJsonAsync($"{item}/assign-unmatched", new { employee_id = leo, page = 5 });
        using var completed = await owner.GetAtAsync(item);

        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, listDenied.StatusCode);
        Assert.Equal(2, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("unmatched_pages_report").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, absent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, delivered.StatusCode);
        Assert.Equal(HttpStatusCode.Created, fourth.StatusCode);
        Assert.Equal(HttpStatusCode.Created, fifth.StatusCode);
        var done = (await completed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("completed", done.GetProperty("status").GetString());
        Assert.Equal(5, done.GetProperty("matched_pages").GetInt32());
        Assert.Equal(4, done.GetProperty("deliveries").GetArrayLength());
    }

    /// <summary>An employee reads only their own records and proposes changes that human resources reviews.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SelfService_ShowsOwnRecords_AndReviewsChanges()
    {
        var world = await factory.SeedPurchasesWorldAsync("HcmSelf");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var ada = await HireAsync(owner, world.MemberEmail, "self@example.test");
        var files = $"/api/v1/hr/employees/{ada}/documents";
        using var visible = await UploadToAsync(owner, files, Pdf("contract"), ("document_type", "contract"), ("title", "Contract"), ("visible_to_employee", "1"));
        using var hidden = await UploadToAsync(owner, files, Pdf("notes"), ("document_type", "other"), ("title", "Notes"));
        var shownId = (await visible.ReadJsonAsync()).GetProperty("data").Id();
        var hiddenId = (await hidden.ReadJsonAsync()).GetProperty("data").Id();

        using var profile = await member.GetAtAsync("/api/v1/hr/me");
        using var documents = await member.GetAtAsync("/api/v1/hr/me/documents");
        using var download = await member.GetAtAsync($"/api/v1/hr/me/documents/{shownId}/download?inline=true");
        using var secret = await member.GetAtAsync($"/api/v1/hr/me/documents/{hiddenId}/download");
        using var dossier = await member.GetAtAsync($"{Hcm}/me/dossier");
        using var unlinked = await reader.GetAtAsync("/api/v1/hr/me");
        using var unlinkedRequest = await reader.PostAsJsonAsync($"{Hcm}/me/change-requests", new { proposed_payload = new { domicile_city = "Lugano" } });

        Assert.Equal(ada, (await profile.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(1, (await documents.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("inline", download.Content.Headers.ContentDisposition?.DispositionType);
        Assert.Equal(HttpStatusCode.NotFound, secret.StatusCode);
        Assert.Equal("ess_self", (await dossier.ReadJsonAsync()).GetProperty("data").GetProperty("access_level").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, unlinked.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, unlinkedRequest.StatusCode);

        var mine = $"{Hcm}/me/change-requests";
        using var emptyRequest = await member.PostAsJsonAsync(mine, new { });
        using var forbiddenField = await member.PostAsJsonAsync(mine, new { proposed_payload = new { base_annual_salary = 1 } });
        var first = await member.CreateAsync(mine, new { proposed_payload = new { domicile_city = "Lugano", iban = "CH93 0076 2011 6238 5295 7" } });
        var second = await member.CreateAsync(mine, new { field_group = "bank", proposed_payload = new { bank_name = "BancaStato" } });
        var requests = $"{Hcm}/change-requests";
        using var listed = await owner.GetAtAsync(requests);
        using var listDenied = await reader.GetAtAsync(requests);
        using var noDecision = await owner.PostAsJsonAsync($"{requests}/{first.Id()}/review", new { });
        using var approved = await owner.PostAsJsonAsync($"{requests}/{first.Id()}/review", new { status = "approved" });
        using var again = await owner.PostAsJsonAsync($"{requests}/{first.Id()}/review", new { status = "approved" });
        using var rejected = await owner.PostAsJsonAsync($"{requests}/{second.Id()}/review", new { status = "rejected", rejection_reason = "no proof" });
        using var absent = await owner.PostAsJsonAsync($"{requests}/{Guid.NewGuid()}/review", new { status = "approved" });
        using var after = await owner.GetAtAsync($"{Hcm}/employees/{ada}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyRequest.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, forbiddenField.StatusCode);
        Assert.Equal("pending", first.GetProperty("status").GetString());
        Assert.Equal(2, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, listDenied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noDecision.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("no proof", (await rejected.ReadJsonAsync()).GetProperty("data").GetProperty("rejection_reason").GetString());
        Assert.Equal(HttpStatusCode.NotFound, absent.StatusCode);
        var record = (await after.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Lugano", record.GetProperty("domicile_city").GetString());
        Assert.Equal("CH9300762011623852957", record.GetProperty("iban").GetString());
        Assert.NotEqual("BancaStato", record.GetProperty("bank_name").GetString());
    }

    private static Uri Uri(string path) => new(path, UriKind.Relative);

    private static byte[] Pdf(params string[] pages)
    {
        using var builder = new PdfDocumentBuilder();
        var font = builder.AddStandard14Font(Standard14Font.Helvetica);
        foreach (var text in pages)
        {
            builder.AddPage(PageSize.A4).AddText(text, 12, new PdfPoint(25, 700), font);
        }

        return builder.Build();
    }

    private static Task<HttpResponseMessage> UploadAsync(HttpClient client, byte[] content, params (string Key, string Value)[] fields) =>
        UploadToAsync(client, Split, content, fields);

    private static async Task<HttpResponseMessage> UploadToAsync(HttpClient client, string path, byte[] content, params (string Key, string Value)[] fields)
    {
        using var form = new MultipartFormDataContent { { new ByteArrayContent(content), "file", "payroll.pdf" } };
        foreach (var (key, value) in fields)
        {
            form.Add(new StringContent(value), key);
        }

        return await client.PostAsync(Uri(path), form);
    }

    private async Task<string> HireAsync(HttpClient client, string userEmail, string email)
    {
        var userId = await factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == userEmail)).Id);
        var hired = await client.CreateAsync("/api/v1/hr/employees", new { first_name = "Ada", last_name = "Rossi", work_email = email, base_annual_salary = 52000, hire_date = "2026-01-01", user_id = userId });
        return hired.Id();
    }
}
