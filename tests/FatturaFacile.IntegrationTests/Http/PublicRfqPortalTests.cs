// <copyright file="PublicRfqPortalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementRfqsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PublicRfqPortalTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Show_OpensTheInvitationWithoutAnySession()
    {
        var setup = await SeedAsync("PortalShow");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var data = await anonymous.ReadPortalAsync(setup.Token);

        Assert.Equal(setup.Rfq.ToString(), data.GetProperty("rfq").Id());
        Assert.Equal(1, data.GetProperty("rfq").GetProperty("lines").GetArrayLength());
        Assert.True(data.GetProperty("is_open").GetBoolean());
        Assert.True(data.GetProperty("can_submit").GetBoolean());
        Assert.Equal("viewed", await factory.InvitationStatusAsync(setup.Rfq, setup.Supplier));
        setup.Owner.Dispose();
    }

    [Fact]
    public async Task Show_AcceptsALocale()
    {
        var setup = await SeedAsync("PortalLocale");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.GetAtAsync($"{Portal}/{setup.Token}?locale=de-CH");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        setup.Owner.Dispose();
    }

    [Fact]
    public async Task Show_RejectsAnUnknownTokenWith401()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.GetAtAsync($"{Portal}/{RfqTokensFixture.Unknown}");
        var problem = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("rfq_invitation_token_invalid", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Show_RejectsAnExpiredLinkWith410()
    {
        var setup = await SeedAsync("PortalExpired");
        var expired = await factory.OpenInvitationAsync(setup.Rfq, setup.Supplier, expiresInDays: -1);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.GetAtAsync($"{Portal}/{expired}");
        var problem = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.Gone, response.StatusCode);
        Assert.Equal("rfq_invitation_expired", problem.GetProperty("code").GetString());
        setup.Owner.Dispose();
    }

    [Fact]
    public async Task Show_RejectsACancelledRfqWith410()
    {
        var setup = await SeedAsync("PortalCancelled");
        using var cancel = await setup.Owner.PostAsJsonAsync($"{Rfqs}/{setup.Rfq}/cancel", new { });
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.GetAtAsync($"{Portal}/{setup.Token}");
        using var bid = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/bid", BidBody(setup.Lines, 10m));
        using var decline = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/decline", new { });

        Assert.Equal(HttpStatusCode.Gone, response.StatusCode);
        Assert.Equal(HttpStatusCode.Gone, bid.StatusCode);
        Assert.Equal(HttpStatusCode.Gone, decline.StatusCode);
        setup.Owner.Dispose();
    }

    [Fact]
    public async Task Bid_SubmitsTheBidAndMarksTheInvitation()
    {
        var setup = await SeedAsync("PortalBid");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/bid", BidBody(setup.Lines, 10m));
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("submitted", data.GetProperty("status").GetString());
        Assert.Equal("bid_submitted", await factory.InvitationStatusAsync(setup.Rfq, setup.Supplier));
        Assert.Equal(1, (await factory.RfqStateAsync(setup.Rfq)).Bids);
        setup.Owner.Dispose();
    }

    [Fact]
    public async Task Bid_SavesADraftAndThenSubmitsARevision()
    {
        var setup = await SeedAsync("PortalDraft");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var draft = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/bid", BidBody(setup.Lines, 11m, action: "draft"));
        using var submit = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/bid", BidBody(setup.Lines, 10m));
        using var revert = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/bid", BidBody(setup.Lines, 9m, action: "draft"));
        using var revision = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/bid", BidBody(setup.Lines, 9m));

        Assert.Equal("draft", (await draft.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, revert.StatusCode);
        Assert.Equal(HttpStatusCode.OK, revision.StatusCode);
        Assert.Equal("revised", (await revision.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(1, (await factory.RfqStateAsync(setup.Rfq)).Bids);
        setup.Owner.Dispose();
    }

    [Fact]
    public async Task Bid_AcceptsAMultipartFormWithAQuoteAttachment()
    {
        var setup = await SeedAsync("PortalMultipart");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var form = new MultipartFormDataContent
        {
            { new StringContent("submit"), "action" },
            { new StringContent("EUR"), "currency_code" },
            { new StringContent($"[{{\"rfq_line_id\":\"{setup.Lines[0]}\",\"quoted_quantity\":5,\"unit_price\":10}}]"), "lines" },
        };
        var file = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes("%PDF-1.4 quote"));
        form.Add(file, "quote_attachment", "quote.pdf");

        using var response = await anonymous.PostAsync($"{Portal}/{setup.Token}/bid", form);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("quote.pdf", (await response.ReadJsonAsync()).GetProperty("data").GetProperty("quote_attachment_file_name").GetString());
        setup.Owner.Dispose();
    }

    [Fact]
    public async Task Bid_RejectsInvalidPayloadsWith422()
    {
        var setup = await SeedAsync("PortalBidInvalid");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var empty = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/bid", new { });
        using var badValues = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/bid", new { action = "send", lines = new[] { new { rfq_line_id = setup.Lines[0], unit_price = -1 } } });
        using var foreignLine = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/bid", BidBody([Guid.NewGuid()], 10m));
        using var noPrice = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/bid", new { lines = new[] { new { rfq_line_id = setup.Lines[0] } } });
        using var allNoBid = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/bid", new { lines = new[] { new { rfq_line_id = setup.Lines[0], is_no_bid = true } } });
        using var duplicate = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/bid", new { lines = new[] { new { rfq_line_id = setup.Lines[0], unit_price = 1 }, new { rfq_line_id = setup.Lines[0], unit_price = 2 } } });
        using var notJson = await anonymous.PostAsync($"{Portal}/{setup.Token}/bid", new StringContent("not json", System.Text.Encoding.UTF8, "application/json"));

        Assert.Equal(["lines"], await empty.ErrorKeysAsync());
        Assert.Equal(["action", "lines.0.unit_price"], await badValues.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignLine.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noPrice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, allNoBid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notJson.StatusCode);
        Assert.Equal(0, (await factory.RfqStateAsync(setup.Rfq)).Bids);
        setup.Owner.Dispose();
    }

    [Fact]
    public async Task Bid_AnswersABadTokenBeforeABadPayload()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.PostAsJsonAsync($"{Portal}/{RfqTokensFixture.Unknown}/bid", new { action = "send" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Bid_IsRefusedAfterTheInvitationWasDeclined()
    {
        var setup = await SeedAsync("PortalUsed");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var decline = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/decline", new { reason = "No capacity" });

        using var bid = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/bid", BidBody(setup.Lines, 10m));
        using var again = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/decline", new { });

        Assert.Equal(HttpStatusCode.OK, decline.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("declined", await factory.InvitationStatusAsync(setup.Rfq, setup.Supplier));
        setup.Owner.Dispose();
    }

    [Fact]
    public async Task Bid_IsRefusedAfterTheDeadline()
    {
        var setup = await SeedAsync("PortalDeadline");
        await factory.ForceAsync<Rfq>(setup.Rfq, "SubmissionDeadline", DateTime.UtcNow.AddHours(-1));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/bid", BidBody(setup.Lines, 10m));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("submission_deadline", await response.ErrorKeysAsync());
        setup.Owner.Dispose();
    }

    [Fact]
    public async Task Bid_IsRefusedAndDeclineToo_WhenTheRfqIsNoLongerOpen()
    {
        var setup = await SeedAsync("PortalNotOpen");
        await factory.ForceAsync<Rfq>(setup.Rfq, "Status", RfqStatuses.UnderEvaluation);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var bid = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/bid", BidBody(setup.Lines, 10m));
        using var decline = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/decline", new { });
        var view = await anonymous.ReadPortalAsync(setup.Token);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, bid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, decline.StatusCode);
        Assert.False(view.GetProperty("is_open").GetBoolean());
        setup.Owner.Dispose();
    }

    [Fact]
    public async Task Decline_RecordsTheReason()
    {
        var setup = await SeedAsync("PortalDecline");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/decline", new { reason = "Out of stock" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("declined", data.GetProperty("status").GetString());
        Assert.Equal("Out of stock", data.GetProperty("declined_reason").GetString());
        setup.Owner.Dispose();
    }

    [Fact]
    public async Task Decline_AcceptsAnEmptyBodyAndRejectsATooLongReason()
    {
        var setup = await SeedAsync("PortalDeclineBody");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var tooLong = await anonymous.PostAsJsonAsync($"{Portal}/{setup.Token}/decline", new { reason = new string('r', 1001) });
        using var empty = await anonymous.PostAsync($"{Portal}/{setup.Token}/decline", content: null);
        using var unknown = await anonymous.PostAsJsonAsync($"{Portal}/{RfqTokensFixture.Unknown}/decline", new { });

        Assert.Equal(["reason"], await tooLong.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknown.StatusCode);
        setup.Owner.Dispose();
    }

    [Fact]
    public async Task Attachments_AreDownloadableOnlyWhenVisibleToTheSupplier()
    {
        var setup = await SeedAsync("PortalAttachments", withAttachments: true);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var visible = await anonymous.GetAtAsync($"{Portal}/{setup.Token}/attachments/{setup.Visible}");
        using var hidden = await anonymous.GetAtAsync($"{Portal}/{setup.Token}/attachments/{setup.Hidden}");
        using var unknownToken = await anonymous.GetAtAsync($"{Portal}/{RfqTokensFixture.Unknown}/attachments/{setup.Visible}");
        var view = await anonymous.ReadPortalAsync(setup.Token);

        Assert.Equal(HttpStatusCode.OK, visible.StatusCode);
        Assert.Equal("public spec", await visible.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknownToken.StatusCode);
        Assert.Equal(1, view.GetProperty("rfq").GetProperty("attachments").GetArrayLength());
        setup.Owner.Dispose();
    }

    [Fact]
    public async Task Portal_OfAnotherTenant_CannotReachAnotherRfq()
    {
        var first = await SeedAsync("PortalTenantA", withAttachments: true);
        var second = await SeedAsync("PortalTenantB");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var crossAttachment = await anonymous.GetAtAsync($"{Portal}/{second.Token}/attachments/{first.Visible}");
        var view = await anonymous.ReadPortalAsync(second.Token);

        Assert.Equal(HttpStatusCode.NotFound, crossAttachment.StatusCode);
        Assert.Equal(second.Rfq.ToString(), view.GetProperty("rfq").Id());
        first.Owner.Dispose();
        second.Owner.Dispose();
    }

    private async Task<PortalSetup> SeedAsync(string label, bool withAttachments = false)
    {
        var world = await factory.SeedProcurementWorldAsync(label);
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1", "Acme");
        var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rfq = await owner.CreateRfqAsync([supplier]);
        var visible = Guid.Empty;
        var hidden = Guid.Empty;
        if (withAttachments)
        {
            visible = await owner.UploadAttachmentAsync(rfq, "public.pdf", "public spec", visible: true);
            hidden = await owner.UploadAttachmentAsync(rfq, "internal.pdf", "internal notes", visible: false);
        }

        await owner.PublishRfqAsync(rfq);
        var token = await factory.OpenInvitationAsync(rfq, supplier);
        return new PortalSetup(world.Tenant, supplier, rfq, token, await factory.RfqLineIdsAsync(rfq), owner, visible, hidden);
    }

    private sealed record PortalSetup(Guid Tenant, Guid Supplier, Guid Rfq, string Token, Guid[] Lines, HttpClient Owner, Guid Visible, Guid Hidden);

    private static class RfqTokensFixture
    {
        public const string Unknown = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";
    }
}
