// <copyright file="DmsOcrJobsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The OCR jobs found by their own identifier, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsOcrJobsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsDocumentTestSupport.Documents;
    private const string Jobs = DmsTestSupport.Root + "/ocr-jobs";

    /// <summary>A job is read by its identifier, with the text only on request, and read again on retry.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Jobs_AreReadAndRetried()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsOcrJobs");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await member.UploadTextAsync("Note", "Hello jobs");
        var job = await QueueAsync(member, id);

        using var plain = await reader.GetAsync($"{Jobs}/{job}");
        using var withText = await reader.GetAsync($"{Jobs}/{job}?include_text=true");
        using var numeric = await reader.GetAsync($"{Jobs}/{job}?include_text=1");
        using var retried = await member.PostAsync(new Uri($"{Jobs}/{job}/retry", UriKind.Relative), content: null);
        var again = (await retried.ReadJsonAsync()).GetProperty("data");
        var actions = await owner.AuditActionsAsync(id);

        Assert.Equal(HttpStatusCode.OK, plain.StatusCode);
        var hidden = (await plain.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(job, hidden.GetProperty("id").GetGuid());
        Assert.Equal("completed", hidden.GetProperty("status").GetString());
        Assert.Equal(1, hidden.GetProperty("attempts").GetInt32());
        Assert.Equal(JsonValueKind.Null, hidden.GetProperty("text_content").ValueKind);
        Assert.Equal("Hello jobs", (await withText.ReadJsonAsync()).GetProperty("data").GetProperty("text_content").GetString());
        Assert.Equal("Hello jobs", (await numeric.ReadJsonAsync()).GetProperty("data").GetProperty("text_content").GetString());
        Assert.Equal(HttpStatusCode.OK, retried.StatusCode);
        Assert.Equal(2, again.GetProperty("attempts").GetInt32());
        Assert.Equal("completed", again.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, again.GetProperty("text_content").ValueKind);
        Assert.Contains("DMS_OCR_RUN", actions);
    }

    /// <summary>A failed job can be retried; the rules cover the rights, the visibility and a missing version.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Jobs_ApplyTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsOcrJobsRules");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var scan = await member.UploadedAsync("Scan", "ocr-jobs-scan");
        var secret = await owner.UploadTextAsync("Secret", "Secret text");
        var orphan = await member.UploadTextAsync("Orphan", "Orphan text");
        await factory.ChangeDocumentAsync(secret, d => d.IsConfidential = true);
        var failed = await QueueAsync(member, scan);
        var hidden = await QueueAsync(owner, secret);
        var lost = await QueueAsync(member, orphan);
        var version = (await factory.StoredVersionsAsync(orphan))[0];
        await factory.InGlobalScopeAsync(async db =>
        {
            db.Set<DmsDocumentVersion>().Remove(await db.Set<DmsDocumentVersion>().IgnoreQueryFilters().FirstAsync(v => v.Id == version.Id));
            _ = await db.SaveChangesAsync();
            return 0;
        });

        using var failedJob = await member.GetAsync($"{Jobs}/{failed}");
        using var retriedFailure = await member.PostAsync(new Uri($"{Jobs}/{failed}/retry", UriKind.Relative), content: null);
        using var readOnly = await reader.PostAsync(new Uri($"{Jobs}/{failed}/retry", UriKind.Relative), content: null);
        using var hiddenRead = await member.GetAsync($"{Jobs}/{hidden}");
        using var hiddenRetry = await member.PostAsync(new Uri($"{Jobs}/{hidden}/retry", UriKind.Relative), content: null);
        using var unknownRead = await member.GetAsync($"{Jobs}/{Guid.NewGuid()}");
        using var unknownRetry = await member.PostAsync(new Uri($"{Jobs}/{Guid.NewGuid()}/retry", UriKind.Relative), content: null);
        using var lostRetry = await member.PostAsync(new Uri($"{Jobs}/{lost}/retry", UriKind.Relative), content: null);
        var failure = (await retriedFailure.ReadJsonAsync()).GetProperty("data");

        Assert.Equal("failed", (await failedJob.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, retriedFailure.StatusCode);
        Assert.Equal("failed", failure.GetProperty("status").GetString());
        Assert.Equal("no_text_layer", failure.GetProperty("failure_reason").GetString());
        Assert.Equal(2, failure.GetProperty("attempts").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenRead.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenRetry.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownRead.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownRetry.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, lostRetry.StatusCode);
    }

    private static async Task<Guid> QueueAsync(HttpClient client, Guid document)
    {
        using var response = await client.PostAsync(new Uri($"{Route}/{document}/ocr", UriKind.Relative), content: null);
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid();
    }
}
