// <copyright file="QualityEvidenceAuditTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The evidence and the audits of the quality module.</summary>
/// <param name="factory">The API host.</param>
public sealed class QualityEvidenceAuditTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/quality";
    private const string Pdf = "%PDF-1.7 report";

    [Fact]
    public async Task Evidence_IsAttached_Served_Captioned_AndRemoved()
    {
        var world = await factory.SeedPurchasesWorldAsync("QualityEvidence");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = (await client.CreateAsync($"{Root}/nonconformities", new { title = "Dent", source = "internal" })).Id();
        var action = (await client.CreateAsync($"{Root}/capa-actions", new { title = "Fix", owner_id = world.Owner, due_date = "2030-01-01", nonconformity_id = id })).Id();
        var standalone = (await client.CreateAsync($"{Root}/capa-actions", new { title = "Train", owner_id = world.Owner, due_date = "2030-01-01" })).Id();
        var list = $"{Root}/nonconformities/{id}/evidence";

        using var photoForm = Form("..\\photo.png", [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A], "Before");
        using var photo = await client.PostAsync(new Uri(list, UriKind.Relative), photoForm);
        using var pdfForm = Form("report.pdf", Encoding.UTF8.GetBytes(Pdf), caption: null);
        using var pdf = await client.PostAsync(new Uri($"{Root}/capa-actions/{action}/evidence", UriKind.Relative), pdfForm);
        using var looseForm = Form("notes.txt", Encoding.UTF8.GetBytes("notes"), caption: null);
        using var loose = await client.PostAsync(new Uri($"{Root}/capa-actions/{standalone}/evidence", UriKind.Relative), looseForm);
        using var scriptForm = Form("a.html", Encoding.UTF8.GetBytes("<html>"), caption: null);
        using var script = await client.PostAsync(new Uri(list, UriKind.Relative), scriptForm);
        using var fakeForm = Form("fake.png", Encoding.UTF8.GetBytes("<html>"), new string('a', 256));
        using var fake = await client.PostAsync(new Uri(list, UriKind.Relative), fakeForm);
        using var deniedForm = Form("x.txt", Encoding.UTF8.GetBytes("x"), caption: null);
        using var denied = await reader.PostAsync(new Uri(list, UriKind.Relative), deniedForm);

        Assert.Equal(HttpStatusCode.Created, photo.StatusCode);
        var stored = (await photo.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("photo.png", stored.GetProperty("original_name").GetString());
        Assert.Equal("photo", stored.GetProperty("kind").GetString());
        Assert.True(stored.GetProperty("is_image").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, pdf.StatusCode);
        Assert.Equal(HttpStatusCode.Created, loose.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, script.StatusCode);
        var errors = await fake.ReadJsonAsync();
        Assert.True(errors.HasError("file"));
        Assert.True(errors.HasError("caption"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        var evidence = $"{Root}/evidence/{stored.Id()}";
        using var file = await client.GetAtAsync($"{evidence}/file");
        using var download = await client.GetAtAsync($"{Root}/evidence/{(await pdf.ReadJsonAsync()).GetProperty("data").Id()}/file");
        using var captioned = await client.PutAsJsonAsync(evidence, new { caption = "After" });
        using var tooLong = await client.PutAsJsonAsync(evidence, new { caption = new string('a', 256) });
        using var listed = await client.GetAtAsync(list);
        using var detail = await client.GetAtAsync($"{Root}/nonconformities/{id}");
        using var report = await client.GetAtAsync($"{Root}/nonconformities/{id}/report");

        Assert.Equal("image/png", file.Content.Headers.ContentType!.MediaType);
        Assert.Equal("inline", file.Content.Headers.ContentDisposition!.DispositionType);
        Assert.Equal("attachment", download.Content.Headers.ContentDisposition!.DispositionType);
        Assert.Equal(Pdf, await download.Content.ReadAsStringAsync());
        Assert.Equal("After", (await captioned.ReadJsonAsync()).GetProperty("data").GetProperty("caption").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(2, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await detail.ReadJsonAsync()).GetProperty("data").GetProperty("evidence").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, report.StatusCode);

        using var removed = await client.DeleteAtAsync(evidence);
        using var gone = await client.GetAtAsync($"{evidence}/file");
        using var cancelled = await client.PostAsJsonAsync($"{Root}/nonconformities/{id}/cancel", new { reason = "Duplicate" });
        using var lockedForm = Form("late.txt", Encoding.UTF8.GetBytes("late"), caption: null);
        using var locked = await client.PostAsync(new Uri(list, UriKind.Relative), lockedForm);

        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
    }

    [Fact]
    public async Task Audits_ArePlanned_Performed_AndTheirFindingsFollowTheNonconformity()
    {
        var world = await factory.SeedPurchasesWorldAsync("QualityAudit");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var audits = $"{Root}/audits";

        var planned = await client.CreateAsync(audits, new { title = "ISO 9001", planned_date = "2030-03-01", lead_auditor_id = world.Owner, checklist = new[] { new { clause = "7.1", requirement = "Resources" }, new { clause = "8.5", requirement = "Production" } } });
        var audit = $"{audits}/{planned.Id()}";
        var first = planned.GetProperty("checklist")[0].Id();
        var second = planned.GetProperty("checklist")[1].Id();
        var other = (await client.CreateAsync(audits, new { title = "Supplier", audit_type = "supplier", planned_date = "2030-04-01" })).Id();

        using var invalid = await client.PostAsJsonAsync(audits, new { audit_type = "x", lead_auditor_id = Guid.NewGuid(), checklist = new[] { new { clause = "1" } } });
        using var denied = await reader.PostAsJsonAsync(audits, new { title = "x", planned_date = "2030-01-01" });
        using var listed = await client.GetAtAsync($"{audits}?status=planned&audit_type=supplier");
        using var changed = await client.PutAsJsonAsync(audit, new { auditee = "Line 1" });
        using var tooEarly = await client.PutAsJsonAsync($"{audit}/checklist/{first}", new { result = "conforming" });
        using var noFinding = await client.PostAsJsonAsync($"{audit}/findings", new { classification = "observation", description = "x" });
        using var started = await client.PostAtAsync($"{audit}/start");
        using var frozen = await client.PutAsJsonAsync(audit, new { title = "Again" });
        using var pending = await client.PostAtAsync($"{audit}/complete");
        using var recorded = await client.PutAsJsonAsync($"{audit}/checklist/{first}", new { result = "conforming", notes = "Fine" });
        using var badResult = await client.PutAsJsonAsync($"{audit}/checklist/{first}", new { result = "x" });
        using var wrongItem = await client.PutAsJsonAsync($"{audits}/{other}/checklist/{first}", new { result = "conforming" });
        using var minor = await client.PostAsJsonAsync($"{audit}/findings", new { classification = "minor_nc", description = "Missing records", checklist_item_id = second, owner_id = world.Owner });
        using var observation = await client.PostAsJsonAsync($"{audit}/findings", new { classification = "observation", description = "Labels" });
        using var completed = await client.PostAsJsonAsync($"{audit}/complete", new { summary = "Done" });
        using var lateCancel = await client.PostAtAsync($"{audit}/cancel");
        using var cancelled = await client.PostAtAsync($"{audits}/{other}/cancel");
        using var missing = await client.GetAtAsync($"{audits}/{Guid.NewGuid()}");

        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "title", "planned_date", "audit_type", "lead_auditor_id", "checklist.0.requirement" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("Line 1", (await changed.ReadJsonAsync()).GetProperty("data").GetProperty("auditee").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooEarly.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFinding.StatusCode);
        Assert.Equal(HttpStatusCode.OK, started.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, frozen.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, pending.StatusCode);
        Assert.Equal(HttpStatusCode.OK, recorded.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badResult.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, wrongItem.StatusCode);
        Assert.Equal(HttpStatusCode.Created, minor.StatusCode);
        Assert.Equal(HttpStatusCode.Created, observation.StatusCode);
        Assert.Equal("completed", (await completed.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lateCancel.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        var record = (await minor.ReadJsonAsync()).GetProperty("data").GetProperty("nonconformity_id").GetString();
        using var closed = await client.PostAtAsync($"{Root}/nonconformities/{record}/close");
        using var shown = await client.GetAtAsync(audit);

        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        var detail = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("nonconforming", detail.GetProperty("checklist")[1].GetProperty("result").GetString());
        Assert.Equal("closed", detail.GetProperty("findings")[0].GetProperty("status").GetString());
        Assert.Equal("open", detail.GetProperty("findings")[1].GetProperty("status").GetString());
    }

    private static MultipartFormDataContent Form(string name, byte[] content, string? caption)
    {
        var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(content);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        form.Add(file, "file", name);
        if (caption is not null)
        {
            form.Add(new StringContent(caption), "caption");
        }

        return form;
    }
}
