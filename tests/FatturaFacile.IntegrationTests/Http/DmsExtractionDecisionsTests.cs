// <copyright file="DmsExtractionDecisionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Confirming and rejecting the fields proposed for a document over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsExtractionDecisionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsDocumentTestSupport.Documents;
    private const string Extractions = DmsTestSupport.Root + "/extractions";
    private const string Invoice = "ACME SA CHE-123.456.789 MWST\nInvoice no. 2026-0042 of 12.03.2026\nTotal CHF 1'234.50\n";

    /// <summary>A person confirms the fields, corrected or not, and the decision is recorded and audited.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Confirm_RecordsTheFields()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsExtractConfirm");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await member.UploadTextAsync("Invoice", Invoice);
        var extraction = await ProposeAsync(member, id);

        using var response = await member.PostAsJsonAsync($"{Extractions}/{extraction}/confirm", new { fields = new Dictionary<string, string?> { ["invoice_number"] = " 2026-0043 ", ["total_amount"] = "1234.50", ["currency"] = null } });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        using var second = await member.PostAsJsonAsync($"{Extractions}/{extraction}/confirm", new { fields = new Dictionary<string, string?>() });
        using var rejectAfter = await member.PostAsync(new Uri($"{Extractions}/{extraction}/reject", UriKind.Relative), content: null);
        var actions = await owner.AuditActionsAsync(id);
        using var listed = await member.GetAsync($"{Route}/{id}/extractions");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("confirmed", data.GetProperty("status").GetString());
        Assert.Equal("2026-0042", data.GetProperty("proposed_fields").GetProperty("invoice_number").GetString());
        var confirmed = data.GetProperty("confirmed_fields");
        Assert.Equal("2026-0043", confirmed.GetProperty("invoice_number").GetString());
        Assert.Equal("1234.50", confirmed.GetProperty("total_amount").GetString());
        Assert.Equal(JsonValueKind.Null, confirmed.GetProperty("currency").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("decided_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejectAfter.StatusCode);
        Assert.Contains("DMS_EXTRACTION_CONFIRMED", actions);
        Assert.Equal("confirmed", (await listed.ReadJsonAsync()).GetProperty("data")[0].GetProperty("status").GetString());
    }

    /// <summary>A person rejects the proposal, and a rejected extraction cannot be confirmed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reject_RecordsTheDecision()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsExtractReject");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await member.UploadTextAsync("Invoice", Invoice);
        var extraction = await ProposeAsync(member, id);

        using var response = await member.PostAsync(new Uri($"{Extractions}/{extraction}/reject", UriKind.Relative), content: null);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        using var confirmAfter = await member.PostAsJsonAsync($"{Extractions}/{extraction}/confirm", new { fields = new Dictionary<string, string?>() });
        using var rejectAgain = await member.PostAsync(new Uri($"{Extractions}/{extraction}/reject", UriKind.Relative), content: null);
        var actions = await owner.AuditActionsAsync(id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("rejected", data.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("confirmed_fields").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("decided_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, confirmAfter.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejectAgain.StatusCode);
        Assert.Contains("DMS_EXTRACTION_REJECTED", actions);
    }

    /// <summary>The rules of the decisions: a failed extraction cannot be decided, fields are validated, and rights and visibility are checked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Decisions_ApplyTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsExtractRules");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var text = await member.UploadTextAsync("Invoice", Invoice);
        var scan = await member.UploadedAsync("Scan", "extract-decide-scan");
        var secret = await owner.UploadTextAsync("Secret", Invoice + "secret");
        await factory.ChangeDocumentAsync(secret, d => d.IsConfidential = true);
        var proposed = await ProposeAsync(member, text);
        var failed = await ProposeAsync(member, scan);
        var hidden = await ProposeAsync(owner, secret);
        var uri = $"{Extractions}/{proposed}";

        using var failedConfirm = await member.PostAsJsonAsync($"{Extractions}/{failed}/confirm", new { fields = new Dictionary<string, string?>() });
        using var failedReject = await member.PostAsync(new Uri($"{Extractions}/{failed}/reject", UriKind.Relative), content: null);
        using var noFields = await member.PostAsJsonAsync($"{uri}/confirm", new { });
        using var nullFields = await member.PostAsJsonAsync($"{uri}/confirm", new { fields = (object?)null });
        using var wrongFields = await member.PostAsJsonAsync($"{uri}/confirm", new { fields = new[] { "a" } });
        using var wrongValue = await member.PostAsJsonAsync($"{uri}/confirm", new { fields = new { total = 5 } });
        using var longValue = await member.PostAsJsonAsync($"{uri}/confirm", new { fields = new Dictionary<string, string?> { ["total"] = new string('v', 256) } });
        using var longName = await member.PostAsJsonAsync($"{uri}/confirm", new { fields = new Dictionary<string, string?> { [new string('k', 101)] = "x" } });
        using var readOnlyConfirm = await reader.PostAsJsonAsync($"{uri}/confirm", new { fields = new Dictionary<string, string?>() });
        using var readOnlyReject = await reader.PostAsync(new Uri($"{uri}/reject", UriKind.Relative), content: null);
        using var hiddenConfirm = await member.PostAsJsonAsync($"{Extractions}/{hidden}/confirm", new { fields = new Dictionary<string, string?>() });
        using var hiddenReject = await member.PostAsync(new Uri($"{Extractions}/{hidden}/reject", UriKind.Relative), content: null);
        using var unknownConfirm = await member.PostAsJsonAsync($"{Extractions}/{Guid.NewGuid()}/confirm", new { fields = new Dictionary<string, string?>() });
        using var unknownReject = await member.PostAsync(new Uri($"{Extractions}/{Guid.NewGuid()}/reject", UriKind.Relative), content: null);
        using var stillPending = await member.GetAsync($"{Route}/{text}/extractions");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, failedConfirm.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, failedReject.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFields.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullFields.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongFields.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongValue.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longValue.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longName.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyConfirm.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyReject.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenConfirm.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenReject.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownConfirm.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownReject.StatusCode);
        Assert.Equal("proposed", (await stillPending.ReadJsonAsync()).GetProperty("data")[0].GetProperty("status").GetString());
    }

    private static async Task<Guid> ProposeAsync(HttpClient client, Guid document)
    {
        using var response = await client.PostAsync(new Uri($"{Route}/{document}/extractions", UriKind.Relative), content: null);
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid();
    }
}
