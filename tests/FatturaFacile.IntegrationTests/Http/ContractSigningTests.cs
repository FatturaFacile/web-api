// <copyright file="ContractSigningTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The signature actions of the contract authoring: sending with the signing tokens, signing in order, declining, cancelling,
/// the expiry of a request, access and tenant isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ContractSigningTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Authoring = "/api/v1/contract-authoring";

    [Fact]
    public async Task Request_IsSent_SignedInOrder_AndCompletes_WithAnAuditTrail()
    {
        var (world, contract) = await SeedContractAsync("SgFlow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var request = await CreateRequestAsync(client, contract, "sequential");

        using var sent = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request}/send", new { });
        var data = await sent.ReportDataAsync();
        var signers = data.GetProperty("request").GetProperty("signers");
        var ada = signers[0].GetProperty("id").GetString()!;
        var bob = signers[1].GetProperty("id").GetString()!;
        var tokens = data.GetProperty("signing_tokens");
        var adaToken = tokens.GetProperty(ada).GetString()!;
        var bobToken = tokens.GetProperty(bob).GetString()!;

        using var again = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request}/send", new { });
        using var bobFirst = await Sign(client, request, bobToken);
        using var wrong = await Sign(client, request, "not-a-token");
        using var noToken = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request}/sign", new { });
        using var adaSigns = await Sign(client, request, adaToken);
        using var adaAgain = await Sign(client, request, adaToken);
        using var bobSigns = await Sign(client, request, bobToken);
        using var late = await Sign(client, request, bobToken);
        using var cancelDone = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request}/cancel", new { });
        using var shown = await client.GetAtAsync($"{Authoring}/signature-requests/{request}");

        Assert.Equal(HttpStatusCode.OK, sent.StatusCode);
        Assert.Equal("sent", data.GetProperty("request").GetProperty("status").GetString());
        Assert.Equal(2, tokens.EnumerateObject().Count());
        Assert.Equal(48, adaToken.Length);
        Assert.StartsWith("internal-", data.GetProperty("request").GetProperty("provider_reference").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bobFirst.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        (await noToken.ReadJsonAsync()).AssertErrors("token");
        Assert.Equal(HttpStatusCode.OK, adaSigns.StatusCode);
        var afterAda = await adaSigns.ReportDataAsync();
        Assert.Equal("sent", afterAda.GetProperty("status").GetString());
        Assert.Equal("signed", afterAda.GetProperty("signers")[0].GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, adaAgain.StatusCode);
        var completed = await bobSigns.ReportDataAsync();
        Assert.Equal("completed", completed.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, completed.GetProperty("completed_at").ValueKind);
        Assert.Equal(64, completed.GetProperty("signers")[1].GetProperty("signature_hash").GetString()!.Length);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, late.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelDone.StatusCode);
        var trail = (await shown.ReportDataAsync()).GetProperty("events").EnumerateArray().Select(e => e.GetProperty("event").GetString()!).ToArray();
        Assert.Equal(["created", "sent", "signed", "signed", "completed"], trail);
        Assert.DoesNotContain(adaToken, await shown.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ParallelRequest_AcceptsAnyOrder_AndARefusalEndsIt()
    {
        var (world, contract) = await SeedContractAsync("SgParallel");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var request = await CreateRequestAsync(client, contract, "parallel");
        using var sent = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request}/send", new { });
        var data = await sent.ReportDataAsync();
        var signers = data.GetProperty("request").GetProperty("signers");
        var tokens = data.GetProperty("signing_tokens");
        var adaToken = tokens.GetProperty(signers[0].GetProperty("id").GetString()!).GetString()!;
        var bobToken = tokens.GetProperty(signers[1].GetProperty("id").GetString()!).GetString()!;

        using var bobSigns = await Sign(client, request, bobToken);
        using var noReason = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request}/decline", new { token = adaToken });
        using var wrong = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request}/decline", new { token = "nope", reason = "x" });
        using var signedDeclines = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request}/decline", new { token = bobToken, reason = "changed my mind" });
        using var declined = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request}/decline", new { token = adaToken, reason = "Terms are not acceptable" });
        using var signAfter = await Sign(client, request, adaToken);
        using var declineAfter = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request}/decline", new { token = adaToken, reason = "again" });
        using var cancelDeclined = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request}/cancel", new { });
        using var shown = await client.GetAtAsync($"{Authoring}/signature-requests/{request}");

        Assert.Equal("sent", (await bobSigns.ReportDataAsync()).GetProperty("status").GetString());
        (await noReason.ReadJsonAsync()).AssertErrors("reason");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, signedDeclines.StatusCode);
        var result = await declined.ReportDataAsync();
        Assert.Equal("declined", result.GetProperty("status").GetString());
        Assert.Equal("Terms are not acceptable", result.GetProperty("signers")[0].GetProperty("decline_reason").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, signAfter.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, declineAfter.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelDeclined.StatusCode);
        var trail = (await shown.ReportDataAsync()).GetProperty("events").EnumerateArray().Select(e => e.GetProperty("event").GetString()!).ToArray();
        Assert.Equal(["created", "sent", "signed", "declined"], trail);
    }

    [Fact]
    public async Task Cancel_ClosesADraftOrASentRequest_AndFreesTheVersion()
    {
        var (world, contract) = await SeedContractAsync("SgCancel");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var version = await client.CreateAsync($"{Authoring}/contracts/supplier/{contract}/versions", new { body = "Text" });
        var first = await CreateRequestForVersionAsync(client, contract, version.Id());
        using var second = await PostRequestForVersionAsync(client, contract, version.Id());

        using var cancelled = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{first}/cancel", new { });
        using var cancelledAgain = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{first}/cancel", new { });
        using var sendCancelled = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{first}/send", new { });
        var next = await CreateRequestForVersionAsync(client, contract, version.Id());
        using var sent = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{next}/send", new { });
        using var cancelSent = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{next}/cancel", new { });
        using var signCancelled = await Sign(client, next, "anything");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.Equal("cancelled", (await cancelled.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelledAgain.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sendCancelled.StatusCode);
        Assert.Equal(HttpStatusCode.OK, sent.StatusCode);
        Assert.Equal("cancelled", (await cancelSent.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, signCancelled.StatusCode);
    }

    [Fact]
    public async Task ARequestPastItsExpiryDay_IsStoredAsExpired_WhenSigningIsTried()
    {
        var (world, contract) = await SeedContractAsync("SgExpiry");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var version = await client.CreateAsync($"{Authoring}/contracts/supplier/{contract}/versions", new { body = "Text" });
        var tomorrow = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var request = await client.CreateAsync($"{Authoring}/contracts/supplier/{contract}/signature-requests", new { document_version_id = version.Id(), expires_on = tomorrow, signers = new[] { new { name = "Ada", email = "ada@example.test" } } });
        using var sent = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request.Id()}/send", new { });
        var token = (await sent.ReportDataAsync()).GetProperty("signing_tokens").EnumerateObject().Single().Value.GetString()!;
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<ContractSignatureRequest>().IgnoreQueryFilters().SingleAsync(r => r.Id == Guid.Parse(request.Id()));
            ctx.Entry(row).Property(r => r.ExpiresOn).CurrentValue = new DateOnly(2020, 1, 1);
            return await ctx.SaveChangesAsync();
        });

        using var expired = await Sign(client, request.Id(), token);
        using var shown = await client.GetAtAsync($"{Authoring}/signature-requests/{request.Id()}");
        using var declineAfter = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request.Id()}/decline", new { token, reason = "late" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, expired.StatusCode);
        var detail = await shown.ReportDataAsync();
        Assert.Equal("expired", detail.GetProperty("status").GetString());
        Assert.Equal("expired", detail.GetProperty("events").EnumerateArray().Last().GetProperty("event").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, declineAfter.StatusCode);
    }

    [Fact]
    public async Task ExpiredRequest_AlsoStopsARefusal()
    {
        var (world, contract) = await SeedContractAsync("SgExpiryDecline");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var version = await client.CreateAsync($"{Authoring}/contracts/supplier/{contract}/versions", new { body = "Text" });
        var later = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var request = await client.CreateAsync($"{Authoring}/contracts/supplier/{contract}/signature-requests", new { document_version_id = version.Id(), expires_on = later, signers = new[] { new { name = "Ada", email = "ada@example.test" } } });
        using var sent = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request.Id()}/send", new { });
        var token = (await sent.ReportDataAsync()).GetProperty("signing_tokens").EnumerateObject().Single().Value.GetString()!;
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<ContractSignatureRequest>().IgnoreQueryFilters().SingleAsync(r => r.Id == Guid.Parse(request.Id()));
            ctx.Entry(row).Property(r => r.ExpiresOn).CurrentValue = new DateOnly(2020, 1, 1);
            return await ctx.SaveChangesAsync();
        });

        using var declined = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request.Id()}/decline", new { token, reason = "late" });
        using var shown = await client.GetAtAsync($"{Authoring}/signature-requests/{request.Id()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, declined.StatusCode);
        Assert.Equal("expired", (await shown.ReportDataAsync()).GetProperty("status").GetString());
    }

    [Fact]
    public async Task SignatureActions_AnswerNotFound_ForUnknownAndForeignRequests()
    {
        var (world, contract) = await SeedContractAsync("SgIsolation");
        var other = await factory.SeedInvoicingWorldAsync("SgIsolationOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var request = await CreateRequestAsync(client, contract, "sequential");
        var unknown = Guid.NewGuid();

        using var send = await stranger.PostAsJsonAsync($"{Authoring}/signature-requests/{request}/send", new { });
        using var sign = await Sign(stranger, request, "x");
        using var decline = await stranger.PostAsJsonAsync($"{Authoring}/signature-requests/{request}/decline", new { token = "x", reason = "y" });
        using var cancel = await stranger.PostAsJsonAsync($"{Authoring}/signature-requests/{request}/cancel", new { });
        using var show = await stranger.GetAtAsync($"{Authoring}/signature-requests/{request}");
        using var unknownSend = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{unknown}/send", new { });
        using var unknownSign = await Sign(client, unknown.ToString(), "x");
        using var unknownDecline = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{unknown}/decline", new { token = "x", reason = "y" });
        using var unknownCancel = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{unknown}/cancel", new { });

        Assert.All(new[] { send, sign, decline, cancel, show, unknownSend, unknownSign, unknownDecline, unknownCancel }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
    }

    [Fact]
    public async Task SignatureActions_NeedWriteAccessToTheContractsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("SgAccess");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "SgMember", TenantRoles.Member);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.NewGuid();
        var body = new { token = "x", reason = "y" };

        using var memberSend = await member.PostAsJsonAsync($"{Authoring}/signature-requests/{id}/send", new { });
        using var readerSend = await reader.PostAsJsonAsync($"{Authoring}/signature-requests/{id}/send", new { });
        using var readerSign = await reader.PostAsJsonAsync($"{Authoring}/signature-requests/{id}/sign", body);
        using var readerDecline = await reader.PostAsJsonAsync($"{Authoring}/signature-requests/{id}/decline", body);
        using var readerCancel = await reader.PostAsJsonAsync($"{Authoring}/signature-requests/{id}/cancel", new { });
        using var anonymousSend = await anonymous.PostAsJsonAsync($"{Authoring}/signature-requests/{id}/send", new { });

        Assert.Equal(HttpStatusCode.Forbidden, memberSend.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerSend.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerSign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDecline.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCancel.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousSend.StatusCode);
    }

    [Fact]
    public async Task Send_WithAnIdempotencyKey_SendsOnce()
    {
        var (world, contract) = await SeedContractAsync("SgIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var request = await CreateRequestAsync(client, contract, "sequential");
        var key = "sg-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync($"{Authoring}/signature-requests/{request}/send", new { }, key);
        using var replay = await client.PostIdempotentAsync($"{Authoring}/signature-requests/{request}/send", new { }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
    }

    private static Task<HttpResponseMessage> Sign(HttpClient client, string request, string token) =>
        client.PostAsJsonAsync($"{Authoring}/signature-requests/{request}/sign", new { token });

    private static async Task<string> CreateRequestAsync(HttpClient client, Guid contract, string order)
    {
        var version = await client.CreateAsync($"{Authoring}/contracts/supplier/{contract}/versions", new { body = "Agreement text" });
        var request = await client.CreateAsync(
            $"{Authoring}/contracts/supplier/{contract}/signature-requests",
            new { document_version_id = version.Id(), order_mode = order, signers = new[] { new { name = "Ada", email = "ada@example.test" }, new { name = "Bob", email = "bob@example.test" } } });
        return request.Id();
    }

    private static Task<HttpResponseMessage> PostRequestForVersionAsync(HttpClient client, Guid contract, string version) =>
        client.PostAsJsonAsync(
            $"{Authoring}/contracts/supplier/{contract}/signature-requests",
            new { document_version_id = version, signers = new[] { new { name = "Ada", email = "ada@example.test" } } });

    private static async Task<string> CreateRequestForVersionAsync(HttpClient client, Guid contract, string version)
    {
        using var response = await PostRequestForVersionAsync(client, contract, version);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReportDataAsync()).Id();
    }

    private async Task<(CatalogWorld World, Guid Contract)> SeedContractAsync(string name)
    {
        var world = await factory.SeedInvoicingWorldAsync(name);
        var supplier = await factory.AddSupplierAsync(world.Tenant, name + "-SUP");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, name + "-1");
        return (world, contract);
    }
}
