// <copyright file="OcrExtractionInboxTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The review inbox of the document extraction over HTTP: queueing, reading, review, confirmation and rejection.</summary>
/// <param name="factory">The API factory.</param>
public sealed class OcrExtractionInboxTests(OcrExtractionFactory factory) : IClassFixture<OcrExtractionFactory>
{
    private const string Inbox = OcrTestSupport.Inbox;

    /// <summary>The in-process engine reads a text document and finds its supplier by the VAT number; the signed link serves the file.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Enqueue_ReadsTheDocumentAndFindsTheSupplier()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrEnqueue");
        await factory.SetSupplierVatAsync(world.Supplier);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var text = OcrTestSupport.InvoiceText("enqueue");
        var document = await owner.UploadInvoiceTextAsync(text);

        var job = await owner.EnqueueAsync(document);
        var again = await owner.EnqueueAsync(document);
        var detail = await owner.ShowAsync(job.GetProperty("id").GetGuid());

        Assert.Equal("ready_for_review", job.GetProperty("status").GetString());
        Assert.Equal("web", job.GetProperty("source_channel").GetString());
        Assert.Equal("supplier_invoice", job.GetProperty("document_category").GetString());
        Assert.Equal("rules", job.GetProperty("extraction_method").GetString());
        Assert.Equal("native", job.GetProperty("ocr_provider_used").GetString());
        Assert.Equal(document, job.GetProperty("dms_document_id").GetGuid());
        Assert.Equal(world.Supplier, job.GetProperty("vendor_id").GetGuid());
        Assert.True(job.GetProperty("overall_confidence_score").GetDecimal() > 0);
        Assert.Equal(JsonValueKind.Null, job.GetProperty("confirmed_at").ValueKind);
        Assert.Equal(job.GetProperty("id").GetGuid(), again.GetProperty("id").GetGuid());
        var extracted = detail.GetProperty("extracted");
        Assert.Equal("FA-2026-1", extracted.GetProperty("header").GetProperty("number").GetString());
        Assert.Equal("2026-03-01", extracted.GetProperty("header").GetProperty("issue_date").GetString());
        Assert.Equal(122.00m, extracted.GetProperty("totals").GetProperty("gross").GetDecimal());
        Assert.Equal("invoice.txt", detail.GetProperty("file_name").GetString());
        Assert.Equal("text/plain", detail.GetProperty("mime_type").GetString());
        Assert.Equal(1, detail.GetProperty("attempts").GetInt32());

        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var url = detail.GetProperty("source_url").GetString()!;
        using var file = await anonymous.GetAsync(new Uri(url, UriKind.Relative));
        using var tampered = await anonymous.GetAsync(new Uri(url.Replace("signature=", "signature=0", StringComparison.Ordinal), UriKind.Relative));
        using var unsigned = await anonymous.GetAsync(new Uri($"/api/v1/ocr-inbox-downloads/{job.GetProperty("id").GetGuid()}", UriKind.Relative));
        Assert.Equal(HttpStatusCode.OK, file.StatusCode);
        Assert.Equal(text, await file.Content.ReadAsStringAsync());
        Assert.Contains("inline", file.Content.Headers.ContentDisposition!.ToString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Forbidden, tampered.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, unsigned.StatusCode);
    }

    /// <summary>A document without a text or without a file gives a failed job that a person can still complete.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Enqueue_FailedJobsExplainWhy()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrFailed");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var empty = await factory.SeedDocumentAsync(world.Tenant, "Without a file");
        var pdf = await owner.UploadedAsync("Scan", "ocr-failed-pdf");

        var missing = await owner.EnqueueAsync(empty, "other");
        var unreadable = await owner.EnqueueAsync(pdf);
        var failed = await owner.ShowAsync(missing.GetProperty("id").GetGuid());

        Assert.Equal("failed", missing.GetProperty("status").GetString());
        Assert.Equal("file_missing", missing.GetProperty("failure_reason").GetString());
        Assert.Equal("other", missing.GetProperty("document_category").GetString());
        Assert.Equal("failed", unreadable.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.String, unreadable.GetProperty("failure_reason").ValueKind);
        Assert.Equal(JsonValueKind.Null, failed.GetProperty("source_url").ValueKind);
        using var draft = await owner.PutAsJsonAsync($"{Inbox}/{missing.GetProperty("id").GetGuid()}/draft", OcrTestSupport.Review());
        Assert.Equal(HttpStatusCode.OK, draft.StatusCode);
    }

    /// <summary>Queueing needs a visible document, a role that writes and a valid body.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Enqueue_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrEnqueueRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var foreign = await factory.SeedDocumentAsync(world.Foreign, "Foreign");
        var document = await owner.UploadInvoiceTextAsync(OcrTestSupport.InvoiceText("enqueue-rules"));

        var bad = new object[]
        {
            new { },
            new { dms_document_id = Guid.Empty },
            new { dms_document_id = "no" },
            new { dms_document_id = document, document_category = "x" },
            new { dms_document_id = document, document_category = 4 },
        };
        var statuses = new List<HttpStatusCode>();
        foreach (var body in bad)
        {
            using var response = await owner.PostAsJsonAsync(Inbox + "/documents", body);
            statuses.Add(response.StatusCode);
        }

        using var missing = await owner.PostAsJsonAsync(Inbox + "/documents", new { dms_document_id = Guid.NewGuid() });
        using var other = await owner.PostAsJsonAsync(Inbox + "/documents", new { dms_document_id = foreign });
        using var readOnly = await reader.PostAsJsonAsync(Inbox + "/documents", new { dms_document_id = document });
        using var denied = await member.PostAsJsonAsync(Inbox + "/documents", new { dms_document_id = document });
        using var unauthorized = await anonymous.PostAsJsonAsync(Inbox + "/documents", new { dms_document_id = document });

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.UnprocessableEntity, status));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The inbox lists the open jobs by default and can be narrowed by state or by job.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Index_ListsTheInbox()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrIndex");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var first = await owner.EnqueueAsync(await owner.UploadInvoiceTextAsync(OcrTestSupport.InvoiceText("index-1")));
        var second = await owner.EnqueueAsync(await owner.UploadedAsync("Scan", "ocr-index-pdf"));
        var firstId = first.GetProperty("id").GetGuid();
        using var confirm = await owner.PostAsJsonAsync($"{Inbox}/{firstId}/confirm", OcrTestSupport.Review());
        Assert.Equal(HttpStatusCode.OK, confirm.StatusCode);

        var open = await Rows(owner, Inbox);
        var failed = await Rows(owner, Inbox + "?status=failed");
        var one = await Rows(owner, $"{Inbox}?job_id={firstId}");
        var small = await Rows(reader, Inbox + "?per_page=1");

        Assert.Equal([second.GetProperty("id").GetGuid()], open.Select(r => r.GetProperty("id").GetGuid()));
        Assert.Single(failed);
        Assert.Equal(firstId, Assert.Single(one).GetProperty("id").GetGuid());
        Assert.Single(small);
        foreach (var path in new[] { Inbox + "?status=confirmed", Inbox + "?job_id=not-a-uuid", Inbox + "?per_page=101" })
        {
            using var response = await owner.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        using var denied = await member.GetAtAsync(Inbox);
        using var unauthorized = await anonymous.GetAtAsync(Inbox);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>A draft is kept apart; a confirmation checks the totals and the supplier, keeps the review and is final.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Review_SavesDraftsAndConfirms()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrConfirm");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var job = await owner.EnqueueAsync(await owner.UploadInvoiceTextAsync(OcrTestSupport.InvoiceText("confirm")));
        var id = job.GetProperty("id").GetGuid();

        using var draft = await owner.PutAsJsonAsync($"{Inbox}/{id}/draft", OcrTestSupport.Review(world.Supplier, gross: 130m));
        var drafted = await owner.ShowAsync(id);
        using var mismatch = await owner.PostAsJsonAsync($"{Inbox}/{id}/confirm", OcrTestSupport.Review(gross: 130m));
        using var stranger = await owner.PostAsJsonAsync($"{Inbox}/{id}/confirm", OcrTestSupport.Review(Guid.NewGuid()));
        using var strangerDraft = await owner.PutAsJsonAsync($"{Inbox}/{id}/draft", OcrTestSupport.Review(Guid.NewGuid()));
        using var confirmed = await owner.PostAsJsonAsync($"{Inbox}/{id}/confirm", OcrTestSupport.Review(world.Supplier, category: "credit_note"));
        var result = (await confirmed.ReadJsonAsync()).GetProperty("data");
        var final = await owner.ShowAsync(id);

        Assert.Equal(HttpStatusCode.OK, draft.StatusCode);
        Assert.Equal("ready_for_review", drafted.GetProperty("job").GetProperty("status").GetString());
        Assert.Equal(130m, drafted.GetProperty("draft").GetProperty("totals").GetProperty("gross").GetDecimal());
        Assert.Equal(JsonValueKind.Null, drafted.GetProperty("reviewed").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mismatch.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, strangerDraft.StatusCode);
        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        Assert.Equal("confirmed", result.GetProperty("status").GetString());
        Assert.Equal("credit_note", result.GetProperty("document_category").GetString());
        Assert.Equal(world.Owner, result.GetProperty("confirmed_by_user_id").GetGuid());
        Assert.Equal(world.Supplier, result.GetProperty("vendor_id").GetGuid());
        Assert.Equal(JsonValueKind.String, result.GetProperty("confirmed_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, result.GetProperty("resulting_entity_id").ValueKind);
        Assert.Equal("CHF", final.GetProperty("reviewed").GetProperty("header").GetProperty("currency").GetString());
        Assert.Equal(0, final.GetProperty("reviewed").GetProperty("lines")[0].GetProperty("source_line_index").GetInt32());
        foreach (var (method, suffix) in new[] { (HttpMethod.Post, "confirm"), (HttpMethod.Put, "draft"), (HttpMethod.Post, "rerun"), (HttpMethod.Post, "reject") })
        {
            using var request = new HttpRequestMessage(method, new Uri($"{Inbox}/{id}/{suffix}", UriKind.Relative)) { Content = JsonContent.Create(string.Equals(suffix, "reject", StringComparison.Ordinal) ? new { reason = "late" } : OcrTestSupport.Review()) };
            using var response = await owner.SendAsync(request);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }
    }

    /// <summary>The module that handles the category creates the record of a confirmed document.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Confirm_HandsTheDocumentToItsModule()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrTarget");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var job = await owner.EnqueueAsync(await owner.UploadInvoiceTextAsync(OcrTestSupport.InvoiceText("target")), "expense_receipt");

        using var confirmed = await owner.PostAsJsonAsync($"{Inbox}/{job.GetProperty("id").GetGuid()}/confirm", OcrTestSupport.Review());
        var result = (await confirmed.ReadJsonAsync()).GetProperty("data");

        Assert.Equal("expense", result.GetProperty("resulting_entity_type").GetString());
        Assert.Equal(JsonValueKind.String, result.GetProperty("resulting_entity_id").ValueKind);
    }

    /// <summary>A review needs a header, lines and values of the right type.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Review_ValidatesTheBody()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrReviewRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var job = await owner.EnqueueAsync(await owner.UploadInvoiceTextAsync(OcrTestSupport.InvoiceText("review-rules")));
        var id = job.GetProperty("id").GetGuid();
        var line = new { description = "Item" };
        var header = new { issue_date = "2026-03-01", currency = "EUR" };

        var bad = new object[]
        {
            new { },
            new { header = "x", lines = new[] { line } },
            new { header = new { issue_date = "x", currency = "EUR" }, lines = new[] { line } },
            new { header = new { issue_date = "2026-03-01", currency = "EU" }, lines = new[] { line } },
            new { header, lines = "x" },
            new { header, lines = Array.Empty<object>() },
            new { header, lines = new[] { new { description = string.Empty, vat_rate = 120 } } },
            new { header, lines = new[] { line }, totals = new { net = "x" } },
            new { header, lines = new[] { line }, totals = new { net = 1, vat = 1, gross = 9 } },
            new { header, lines = new[] { line }, purchase_order_ids = new[] { "x" } },
            new { header, lines = new[] { line }, category = "x" },
        };
        foreach (var body in bad)
        {
            using var confirm = await owner.PostAsJsonAsync($"{Inbox}/{id}/confirm", body);
            using var draft = await owner.PutAsJsonAsync($"{Inbox}/{id}/draft", body);
            Assert.True(confirm.StatusCode == HttpStatusCode.UnprocessableEntity, JsonSerializer.Serialize(body));
            Assert.True(draft.StatusCode is HttpStatusCode.UnprocessableEntity or HttpStatusCode.OK);
        }

        using var readOnly = await reader.PostAsJsonAsync($"{Inbox}/{id}/confirm", OcrTestSupport.Review());
        using var denied = await member.PutAsJsonAsync($"{Inbox}/{id}/draft", OcrTestSupport.Review());
        using var unauthorized = await anonymous.PostAsJsonAsync($"{Inbox}/{id}/reject", new { reason = "x" });
        using var unknown = await owner.PostAsJsonAsync($"{Inbox}/{Guid.NewGuid()}/confirm", OcrTestSupport.Review());
        using var unknownDraft = await owner.PutAsJsonAsync($"{Inbox}/{Guid.NewGuid()}/draft", OcrTestSupport.Review());
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownDraft.StatusCode);
    }

    /// <summary>A rejection needs a reason, is final and keeps the reason.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reject_ClosesTheJob()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrReject");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var job = await owner.EnqueueAsync(await owner.UploadInvoiceTextAsync(OcrTestSupport.InvoiceText("reject")));
        var id = job.GetProperty("id").GetGuid();

        using var blank = await owner.PostAsJsonAsync($"{Inbox}/{id}/reject", new { reason = " " });
        using var tooLong = await owner.PostAsJsonAsync($"{Inbox}/{id}/reject", new { reason = new string('r', 501) });
        using var number = await owner.PostAsJsonAsync($"{Inbox}/{id}/reject", new { reason = 5 });
        using var rejected = await owner.PostAsJsonAsync($"{Inbox}/{id}/reject", new { reason = " duplicate " });
        using var again = await owner.PostAsJsonAsync($"{Inbox}/{id}/reject", new { reason = "again" });
        using var rerun = await owner.PostAsync(new Uri($"{Inbox}/{id}/rerun", UriKind.Relative), null);
        using var unknown = await owner.PostAsJsonAsync($"{Inbox}/{Guid.NewGuid()}/reject", new { reason = "x" });
        var detail = await owner.ShowAsync(id);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, number.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rerun.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("rejected", detail.GetProperty("job").GetProperty("status").GetString());
        Assert.Equal("duplicate", detail.GetProperty("rejection_reason").GetString());
    }

    /// <summary>The engines of the company are tried in order: the external one with its API key, then the fallback.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Rerun_UsesTheEnginesOfTheCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrRerun");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var key = "key-" + Guid.NewGuid().ToString("N");
        var scan = await owner.EnqueueAsync(await owner.UploadedAsync("Scan", "ocr-rerun-pdf"));
        var scanId = scan.GetProperty("id").GetGuid();
        var fake = await owner.UploadInvoiceTextAsync(OcrTestSupport.InvoiceText("rerun-fake", "FAKE"));
        var down = await owner.UploadInvoiceTextAsync(OcrTestSupport.InvoiceText("rerun-down", "DOWN"));
        var plain = await owner.UploadInvoiceTextAsync(OcrTestSupport.InvoiceText("rerun-plain"));

        await owner.SetEnginesAsync("tesseract", "native", key);
        var viaProvider = await owner.EnqueueAsync(fake);
        var viaFallback = await owner.EnqueueAsync(down);
        var unreadable = await owner.EnqueueAsync(plain);
        await owner.SetEnginesAsync("aws_textract", null);
        using var unavailable = await owner.PostAsync(new Uri($"{Inbox}/{scanId}/rerun", UriKind.Relative), null);
        await owner.SetEnginesAsync("aws_textract", "native");
        using var recovered = await owner.PostAsync(new Uri($"{Inbox}/{viaFallback.GetProperty("id").GetGuid()}/rerun", UriKind.Relative), null);
        using var readOnly = await reader.PostAsync(new Uri($"{Inbox}/{scanId}/rerun", UriKind.Relative), null);
        using var unknown = await owner.PostAsync(new Uri($"{Inbox}/{Guid.NewGuid()}/rerun", UriKind.Relative), null);

        Assert.Equal("tesseract", viaProvider.GetProperty("ocr_provider_used").GetString());
        Assert.Equal("provider", viaProvider.GetProperty("extraction_method").GetString());
        Assert.Equal(120, viaProvider.GetProperty("llm_tokens_used").GetInt32());
        Assert.Equal(key, FakeOcrProvider.LastApiKey);
        Assert.Equal("native", viaFallback.GetProperty("ocr_provider_used").GetString());
        Assert.Equal("native", unreadable.GetProperty("ocr_provider_used").GetString());
        var failed = (await unavailable.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("failed", failed.GetProperty("status").GetString());
        Assert.Equal("provider_unavailable", failed.GetProperty("failure_reason").GetString());
        Assert.Equal(HttpStatusCode.OK, recovered.StatusCode);
        Assert.Equal(2, (await owner.ShowAsync(viaFallback.GetProperty("id").GetGuid())).GetProperty("attempts").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>A job is private to its company and to the roles that read the inbox.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Show_IsPrivate()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrShow");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var job = await owner.EnqueueAsync(await owner.UploadInvoiceTextAsync(OcrTestSupport.InvoiceText("show")));
        var id = job.GetProperty("id").GetGuid();

        using var unknown = await owner.GetAtAsync($"{Inbox}/{Guid.NewGuid()}");
        using var denied = await member.GetAtAsync($"{Inbox}/{id}");
        using var unauthorized = await anonymous.GetAtAsync($"{Inbox}/{id}");
        using var source = await anonymous.GetAsync(new Uri($"/api/v1/ocr-inbox-downloads/{Guid.NewGuid()}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, source.StatusCode);
    }

    private static async Task<List<JsonElement>> Rows(HttpClient client, string path)
    {
        using var response = await client.GetAtAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(row => row.Clone())];
    }
}
