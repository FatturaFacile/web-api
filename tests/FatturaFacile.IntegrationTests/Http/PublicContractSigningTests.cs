// <copyright file="PublicContractSigningTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The public signing page: the token of the link is the credential, so there is no session; a link that opens nothing answers 404.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class PublicContractSigningTests(ContractSigningFactory factory) : IClassFixture<ContractSigningFactory>
{
    private const string Authoring = "/api/v1/contract-authoring";

    private const string Public = "/api/v1/public/contract-signing";

    [Fact]
    public async Task Link_ShowsThePage_AndTheSignersSignInOrder_UntilTheRequestCompletes()
    {
        var (client, request, adaToken, bobToken) = await SentRequestAsync("PubFlow", "sequential");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var adaView = await anonymous.GetAtAsync($"{Public}/{adaToken}");
        using var bobView = await anonymous.GetAtAsync($"{Public}/{bobToken}");
        using var bobFirst = await anonymous.PostAsJsonAsync($"{Public}/{bobToken}/sign", new { });
        using var adaSigns = await anonymous.PostAsJsonAsync($"{Public}/{adaToken}/sign", new { });
        using var adaAgain = await anonymous.PostAsJsonAsync($"{Public}/{adaToken}/sign", new { });
        using var bobSigns = await anonymous.PostAsJsonAsync($"{Public}/{bobToken}/sign", new { });
        using var late = await anonymous.GetAtAsync($"{Public}/{bobToken}");
        using var shown = await client.GetAtAsync($"{Authoring}/signature-requests/{request}");

        var ada = await adaView.ReportDataAsync();
        Assert.Equal(("sent", "notified", "Ada", true, false), (ada.GetProperty("status").GetString(), ada.GetProperty("signer_status").GetString(), ada.GetProperty("signer_name").GetString(), ada.GetProperty("can_sign").GetBoolean(), ada.GetProperty("waiting_for_previous").GetBoolean()));
        Assert.Equal("Agreement text", ada.GetProperty("body").GetString());
        Assert.Equal(64, ada.GetProperty("document_hash").GetString()!.Length);
        Assert.False(string.IsNullOrWhiteSpace(ada.GetProperty("company_name").GetString()));
        string[] names = [.. ada.GetProperty("signers").EnumerateArray().Select(s => s.GetProperty("name").GetString()!)];
        Assert.Equal(["Ada", "Bob"], names);
        Assert.DoesNotContain("example.test", await adaView.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        var bob = await bobView.ReportDataAsync();
        Assert.Equal((false, true), (bob.GetProperty("can_sign").GetBoolean(), bob.GetProperty("waiting_for_previous").GetBoolean()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bobFirst.StatusCode);
        var afterAda = await adaSigns.ReportDataAsync();
        Assert.Equal(("sent", "signed", false), (afterAda.GetProperty("status").GetString(), afterAda.GetProperty("signer_status").GetString(), afterAda.GetProperty("can_sign").GetBoolean()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, adaAgain.StatusCode);
        var done = await bobSigns.ReportDataAsync();
        Assert.Equal(("completed", "signed"), (done.GetProperty("status").GetString(), done.GetProperty("signer_status").GetString()));
        Assert.Equal("completed", (await late.ReportDataAsync()).GetProperty("status").GetString());
        var trail = (await shown.ReportDataAsync()).GetProperty("events").EnumerateArray().Select(e => e.GetProperty("event").GetString()!).ToArray();
        Assert.Equal(["created", "sent", "signed", "signed", "completed"], trail);
    }

    [Fact]
    public async Task Link_InAParallelRequest_SignsInAnyOrder_AndAPublicRefusalEndsTheRequest()
    {
        var (_, _, adaToken, bobToken) = await SentRequestAsync("PubParallel", "parallel");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var bobSigns = await anonymous.PostAsJsonAsync($"{Public}/{bobToken}/sign", new { });
        using var noReason = await anonymous.PostAsJsonAsync($"{Public}/{adaToken}/decline", new { });
        using var longReason = await anonymous.PostAsJsonAsync($"{Public}/{adaToken}/decline", new { reason = new string('x', 501) });
        using var wrongType = await anonymous.PostAsJsonAsync($"{Public}/{adaToken}/decline", new { reason = 5 });
        using var signedDeclines = await anonymous.PostAsJsonAsync($"{Public}/{bobToken}/decline", new { reason = "changed my mind" });
        using var declined = await anonymous.PostAsJsonAsync($"{Public}/{adaToken}/decline", new { reason = "Terms are not acceptable" });
        using var signAfter = await anonymous.PostAsJsonAsync($"{Public}/{adaToken}/sign", new { });
        using var declineAfter = await anonymous.PostAsJsonAsync($"{Public}/{adaToken}/decline", new { reason = "again" });
        using var view = await anonymous.GetAtAsync($"{Public}/{adaToken}");

        Assert.Equal(HttpStatusCode.OK, bobSigns.StatusCode);
        (await noReason.ReadJsonAsync()).AssertErrors("reason");
        (await longReason.ReadJsonAsync()).AssertErrors("reason");
        (await wrongType.ReadJsonAsync()).AssertErrors("reason");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, signedDeclines.StatusCode);
        var result = await declined.ReportDataAsync();
        Assert.Equal(("declined", "declined", false), (result.GetProperty("status").GetString(), result.GetProperty("signer_status").GetString(), result.GetProperty("can_sign").GetBoolean()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, signAfter.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, declineAfter.StatusCode);
        Assert.Equal("declined", (await view.ReportDataAsync()).GetProperty("status").GetString());
    }

    [Fact]
    public async Task ARequestPastItsExpiryDay_ShowsAsExpired_AndIsStoredAsExpiredWhenSigningIsTried()
    {
        var world = await factory.SeedInvoicingWorldAsync("PubExpiry");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "PubExpiry-SUP");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, "PubExpiry-1");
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
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var view = await anonymous.GetAtAsync($"{Public}/{token}");
        using var sign = await anonymous.PostAsJsonAsync($"{Public}/{token}/sign", new { });
        using var decline = await anonymous.PostAsJsonAsync($"{Public}/{token}/decline", new { reason = "late" });
        using var shown = await client.GetAtAsync($"{Authoring}/signature-requests/{request.Id()}");

        var page = await view.ReportDataAsync();
        Assert.Equal(("expired", false), (page.GetProperty("status").GetString(), page.GetProperty("can_sign").GetBoolean()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sign.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, decline.StatusCode);
        Assert.Equal("expired", (await shown.ReportDataAsync()).GetProperty("status").GetString());
    }

    [Fact]
    public async Task ACancelledRequest_CannotBeSigned_AndShowsItsState()
    {
        var (client, request, adaToken, _) = await SentRequestAsync("PubCancelled", "parallel");
        using var cancel = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request}/cancel", new { });
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var view = await anonymous.GetAtAsync($"{Public}/{adaToken}");
        using var sign = await anonymous.PostAsJsonAsync($"{Public}/{adaToken}/sign", new { });

        var page = await view.ReportDataAsync();
        Assert.Equal(("cancelled", false), (page.GetProperty("status").GetString(), page.GetProperty("can_sign").GetBoolean()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sign.StatusCode);
    }

    [Fact]
    public async Task ALinkThatOpensNothing_AnswersNotFound_WithoutSayingWhy()
    {
        var (_, request, adaToken, _) = await SentRequestAsync("PubInvalid", "parallel");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var unknown = await anonymous.GetAtAsync($"{Public}/{new string('a', 48)}");
        using var blank = await anonymous.GetAtAsync($"{Public}/%20");
        using var unknownSign = await anonymous.PostAsJsonAsync($"{Public}/{new string('b', 48)}/sign", new { });
        using var unknownDecline = await anonymous.PostAsJsonAsync($"{Public}/{new string('c', 48)}/decline", new { reason = "x" });
        using var padded = await anonymous.GetAtAsync($"{Public}/%20{adaToken}%20");
        using var requestId = await anonymous.GetAtAsync($"{Public}/{request}");

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, blank.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownSign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownDecline.StatusCode);
        Assert.Equal(HttpStatusCode.OK, padded.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, requestId.StatusCode);
        Assert.Equal("contract_authoring_signing_link_invalid", (await unknown.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task EachLink_OpensItsOwnCompany_WhateverTheOtherCompaniesHold()
    {
        var (_, _, firstToken, _) = await SentRequestAsync("PubTenantA", "parallel");
        var (_, _, secondToken, _) = await SentRequestAsync("PubTenantB", "parallel");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var first = await anonymous.GetAtAsync($"{Public}/{firstToken}");
        using var second = await anonymous.GetAtAsync($"{Public}/{secondToken}");

        var one = (await first.ReportDataAsync()).GetProperty("company_name").GetString();
        var two = (await second.ReportDataAsync()).GetProperty("company_name").GetString();
        Assert.NotEqual(one, two);
    }

    private async Task<(HttpClient Client, string Request, string AdaToken, string BobToken)> SentRequestAsync(string name, string order)
    {
        var world = await factory.SeedInvoicingWorldAsync(name);
        var supplier = await factory.AddSupplierAsync(world.Tenant, name + "-SUP");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, name + "-1");
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var version = await client.CreateAsync($"{Authoring}/contracts/supplier/{contract}/versions", new { body = "Agreement text" });
        var request = await client.CreateAsync(
            $"{Authoring}/contracts/supplier/{contract}/signature-requests",
            new { document_version_id = version.Id(), order_mode = order, signers = new[] { new { name = "Ada", email = "ada@example.test" }, new { name = "Bob", email = "bob@example.test" } } });
        using var sent = await client.PostAsJsonAsync($"{Authoring}/signature-requests/{request.Id()}/send", new { });
        var data = await sent.ReportDataAsync();
        var signers = data.GetProperty("request").GetProperty("signers");
        var tokens = data.GetProperty("signing_tokens");
        var ada = tokens.GetProperty(signers[0].GetProperty("id").GetString()!).GetString()!;
        var bob = tokens.GetProperty(signers[1].GetProperty("id").GetString()!).GetString()!;
        return (client, request.Id(), ada, bob);
    }
}
