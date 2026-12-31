// <copyright file="ChatMessengerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Infrastructure.CollaborationWorkspace;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.CollaborationWorkspace;

/// <summary>The Slack Web API and the Bot Framework against a scripted provider.</summary>
public sealed class ChatMessengerTests
{
    private const string SlackOk = /*lang=json,strict*/ """{"ok":true,"channel":"C1","ts":"1.2"}""";

    private static readonly Guid Delivery = Guid.NewGuid();

    [Theory]
    [InlineData(null, 3)]
    [InlineData("Approved", 2)]
    public async Task SendCard_Slack_PostsTheBlocks(string? status, int blocks)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(SlackOk));

        var sent = await Messenger(provider).SendCardAsync(Slack(), "U1", Card(status), CancellationToken.None);

        Assert.Equal(new ChatMessageRef("C1", "1.2"), sent);
        var request = Assert.Single(provider.Requests);
        Assert.Equal("https://slack.example.test/api/chat.postMessage", request.Address.AbsoluteUri);
        Assert.Equal("Bearer xoxb", request.Authorization);
        var body = request.Json();
        Assert.Equal("U1", body.GetProperty("channel").GetString());
        Assert.Equal(blocks, body.GetProperty("blocks").GetArrayLength());
        Assert.Equal("*Invoice 7*\nAmount: 10\nDue: today\n<https://erp.example.test/7|Open>", body.GetProperty("blocks")[0].GetProperty("text").GetProperty("text").GetString());
        var last = body.GetProperty("blocks")[blocks - 1];
        if (status is null)
        {
            var buttons = last.GetProperty("elements");
            Assert.Equal("approve", buttons[0].GetProperty("action_id").GetString());
            Assert.Equal("danger", buttons[1].GetProperty("style").GetString());
            Assert.Equal(Delivery.ToString(), buttons[1].GetProperty("value").GetString());
        }
        else
        {
            Assert.Equal(status, last.GetProperty("text").GetProperty("text").GetString());
        }
    }

    [Theory]
    [InlineData(HttpStatusCode.OK, /*lang=json,strict*/ """{"ok":false,"error":"channel_not_found"}""", 1)]
    [InlineData(HttpStatusCode.InternalServerError, SlackOk, 1)]
    [InlineData(HttpStatusCode.OK, "[]", 1)]
    [InlineData(HttpStatusCode.OK, "{}", 1)]
    [InlineData(HttpStatusCode.OK, /*lang=json,strict*/ """{"ok":true,"ts":"1.2"}""", 0)]
    [InlineData(HttpStatusCode.OK, /*lang=json,strict*/ """{"ok":true,"channel":"C1"}""", 0)]
    public async Task SendCard_Slack_WithoutAReference_IsNotSent(HttpStatusCode code, string answer, int warnings)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(answer, code));
        var logger = new RecordingLogger<ChatMessenger>();

        var sent = await Messenger(provider, logger).SendCardAsync(Slack(), "U1", Card(), CancellationToken.None);

        Assert.Null(sent);
        Assert.Equal(warnings, logger.Entries.Count);
    }

    [Fact]
    public async Task Slack_WithoutBotToken_CallsNothing()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(SlackOk));
        var connection = new WorkspaceConnection(WorkspacePlatforms.Slack, "T1", new Dictionary<string, string>(StringComparer.Ordinal));
        var messenger = Messenger(provider);

        var sent = await messenger.SendCardAsync(connection, "U1", Card(), CancellationToken.None);
        var updated = await messenger.UpdateCardAsync(connection, new ChatMessageRef("C1", "1.2"), Card(), CancellationToken.None);

        Assert.Null(sent);
        Assert.False(updated);
        Assert.Empty(provider.Requests);
    }

    [Theory]
    [InlineData("https://stored.example.test/emea/", "https://stored.example.test/emea/v3/conversations")]
    [InlineData(null, "https://bot.example.test/teams/v3/conversations")]
    [InlineData("not a link", "https://bot.example.test/teams/v3/conversations")]
    public async Task SendCard_Teams_OpensAConversationAndPosts(string? serviceUrl, string address)
    {
        using var provider = new ScriptedProviderHandler(TeamsAnswers());

        var sent = await Messenger(provider).SendCardAsync(Teams(serviceUrl), "29:user", Card(), CancellationToken.None);

        Assert.Equal(new ChatMessageRef("conv", "act"), sent);
        Assert.Equal(4, provider.Requests.Count);
        var token = provider.Requests[0];
        Assert.Equal("https://login.example.test/botframework.com/oauth2/v2.0/token", token.Address.AbsoluteUri);
        Assert.Equal("client_credentials", token.Form()["grant_type"]);
        Assert.Equal("https://api.botframework.com/.default", token.Form()["scope"]);
        var conversation = provider.Requests[1];
        Assert.Equal(address, conversation.Address.AbsoluteUri);
        Assert.Equal("Bearer bot-token", conversation.Authorization);
        Assert.Equal("28:ms-client", conversation.Json().GetProperty("bot").GetProperty("id").GetString());
        Assert.Equal("tenant", conversation.Json().GetProperty("channelData").GetProperty("tenant").GetProperty("id").GetString());
        var activity = provider.Requests[3];
        Assert.Equal(address + "/conv/activities", activity.Address.AbsoluteUri);
        var attachment = activity.Json().GetProperty("attachments")[0];
        Assert.Equal("application/vnd.microsoft.card.adaptive", attachment.GetProperty("contentType").GetString());
        Assert.Equal("AdaptiveCard", attachment.GetProperty("content").GetProperty("type").GetString());
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, /*lang=json,strict*/ """{"access_token":"bot-token"}""", HttpStatusCode.OK, "{}", HttpStatusCode.OK, "{}", 1)]
    [InlineData(HttpStatusCode.OK, "{}", HttpStatusCode.OK, "{}", HttpStatusCode.OK, "{}", 1)]
    [InlineData(HttpStatusCode.OK, /*lang=json,strict*/ """{"access_token":""}""", HttpStatusCode.OK, "{}", HttpStatusCode.OK, "{}", 1)]
    [InlineData(HttpStatusCode.OK, null, HttpStatusCode.Forbidden, "{}", HttpStatusCode.OK, "{}", 2)]
    [InlineData(HttpStatusCode.OK, null, HttpStatusCode.OK, "{}", HttpStatusCode.OK, "{}", 2)]
    [InlineData(HttpStatusCode.OK, null, HttpStatusCode.OK, /*lang=json,strict*/ """{"id":"conv"}""", HttpStatusCode.MultipleChoices, "{}", 4)]
    [InlineData(HttpStatusCode.OK, null, HttpStatusCode.OK, /*lang=json,strict*/ """{"id":"conv"}""", HttpStatusCode.Created, "{}", 4)]
    public async Task SendCard_Teams_WithoutAReference_IsNotSent(
        HttpStatusCode tokenStatus,
        string? tokenAnswer,
        HttpStatusCode openStatus,
        string openAnswer,
        HttpStatusCode postStatus,
        string postAnswer,
        int requests)
    {
        using var provider = new ScriptedProviderHandler(request => request.Address.AbsolutePath switch
        {
            var p when p.EndsWith("/token", StringComparison.Ordinal) => ScriptedProviderHandler.Answer(tokenAnswer ?? /*lang=json,strict*/ """{"access_token":"bot-token"}""", tokenStatus),
            var p when p.EndsWith("/activities", StringComparison.Ordinal) => ScriptedProviderHandler.Answer(postAnswer, postStatus),
            _ => ScriptedProviderHandler.Answer(openAnswer, openStatus),
        });

        var sent = await Messenger(provider).SendCardAsync(Teams(serviceUrl: null), "29:user", Card(), CancellationToken.None);

        Assert.Null(sent);
        Assert.Equal(requests, provider.Requests.Count);
    }

    [Theory]
    [InlineData(SlackOk, true)]
    [InlineData(/*lang=json,strict*/ """{"ok":false}""", false)]
    public async Task UpdateCard_Slack_ReportsTheOutcome(string answer, bool expected)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(answer));

        var updated = await Messenger(provider).UpdateCardAsync(Slack(), new ChatMessageRef("C1", "1.2"), Card("Rejected"), CancellationToken.None);

        Assert.Equal(expected, updated);
        var request = Assert.Single(provider.Requests);
        Assert.EndsWith("/api/chat.update", request.Address.AbsoluteUri, StringComparison.Ordinal);
        Assert.Equal("1.2", request.Json().GetProperty("ts").GetString());
    }

    [Theory]
    [InlineData(HttpStatusCode.OK, true)]
    [InlineData(HttpStatusCode.NotFound, false)]
    public async Task UpdateCard_Teams_ReplacesTheActivity(HttpStatusCode status, bool expected)
    {
        using var provider = new ScriptedProviderHandler(TeamsAnswers(status));
        var logger = new RecordingLogger<ChatMessenger>();

        var updated = await Messenger(provider, logger).UpdateCardAsync(Teams(serviceUrl: null), new ChatMessageRef("conv", "act"), Card("Approved"), CancellationToken.None);

        Assert.Equal(expected, updated);
        var request = provider.Requests[1];
        Assert.Equal(HttpMethod.Put, request.Method);
        Assert.Equal("https://bot.example.test/teams/v3/conversations/conv/activities/act", request.Address.AbsoluteUri);
        Assert.Equal(expected ? 0 : 1, logger.Entries.Count);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("9.9")]
    public async Task SendText_Slack_KeepsTheThread(string? thread)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(SlackOk));

        await Messenger(provider).SendTextAsync(Slack(), "C1", "Done", thread, CancellationToken.None);

        var body = Assert.Single(provider.Requests).Json();
        Assert.Equal("Done", body.GetProperty("text").GetString());
        Assert.Equal(thread is not null, body.TryGetProperty("thread_ts", out var value));
        Assert.Equal(thread, thread is null ? null : value.GetString());
    }

    [Fact]
    public async Task SendText_Teams_PostsAnActivity()
    {
        using var provider = new ScriptedProviderHandler(TeamsAnswers());

        await Messenger(provider).SendTextAsync(Teams(serviceUrl: null), "a b", "Done", threadId: null, CancellationToken.None);

        var request = provider.Requests[1];
        Assert.Equal("https://bot.example.test/teams/v3/conversations/a%20b/activities", request.Address.AbsoluteUri);
        Assert.Equal("message", request.Json().GetProperty("type").GetString());
    }

    [Fact]
    public async Task Unfurl_SendsOnePreviewForEachLink()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(SlackOk));
        var messenger = Messenger(provider);
        var previews = new Dictionary<string, ChatPreview>(StringComparer.Ordinal)
        {
            ["https://erp.example.test/1"] = new("First", "One", "https://erp.example.test/1"),
            ["https://erp.example.test/2"] = new("Second", "Two", "https://erp.example.test/2"),
        };

        await messenger.UnfurlAsync(Slack(), new ChatMessageRef("C1", "1.2"), previews, CancellationToken.None);
        await messenger.UnfurlAsync(Slack(), new ChatMessageRef("C1", "1.2"), new Dictionary<string, ChatPreview>(StringComparer.Ordinal), CancellationToken.None);

        var unfurls = provider.Requests[0].Json().GetProperty("unfurls");
        Assert.Equal("Second", unfurls.GetProperty("https://erp.example.test/2").GetProperty("title").GetString());
        Assert.Equal("One", unfurls.GetProperty("https://erp.example.test/1").GetProperty("text").GetString());
        Assert.Empty(provider.Requests[1].Json().GetProperty("unfurls").EnumerateObject());
        Assert.EndsWith("/api/chat.unfurl", provider.Requests[1].Address.AbsoluteUri, StringComparison.Ordinal);
    }

    [Fact]
    public async Task OpenReasonModal_OpensTheView()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(SlackOk));

        await Messenger(provider).OpenReasonModalAsync(Slack(), "trigger", new ReasonModal(Delivery, "Reject", "Reason", "Send", "Back"), CancellationToken.None);

        var body = Assert.Single(provider.Requests).Json();
        Assert.Equal("trigger", body.GetProperty("trigger_id").GetString());
        var view = body.GetProperty("view");
        Assert.Equal("approval_reject_modal", view.GetProperty("callback_id").GetString());
        Assert.Equal(Delivery.ToString(), view.GetProperty("private_metadata").GetString());
        Assert.Equal("Back", view.GetProperty("close").GetProperty("text").GetString());
        Assert.Equal("reason_block", view.GetProperty("blocks")[0].GetProperty("block_id").GetString());
    }

    [Fact]
    public async Task Respond_PostsToTheSlackResponseHost()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer("ok"));

        await Messenger(provider).RespondAsync("https://hooks.slack.com/actions/T1/2", "Saved", CancellationToken.None);

        var request = Assert.Single(provider.Requests);
        Assert.Null(request.Authorization);
        Assert.Equal("ephemeral", request.Json().GetProperty("response_type").GetString());
        Assert.False(request.Json().GetProperty("replace_original").GetBoolean());
    }

    [Theory]
    [InlineData("not a link")]
    [InlineData("ws://hooks.slack.com/actions")]
    [InlineData("https://evil.example.test/actions")]
    public async Task Respond_IgnoresOtherAddresses(string responseUrl)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer("ok"));

        await Messenger(provider).RespondAsync(responseUrl, "Saved", CancellationToken.None);

        Assert.Empty(provider.Requests);
    }

    [Fact]
    public void RenderAdaptiveCard_OffersTheDecisionOnlyWhilePending()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer("{}"));
        var messenger = Messenger(provider);

        var pending = JsonSerializer.SerializeToElement(messenger.RenderAdaptiveCard(Card()));
        var decided = JsonSerializer.SerializeToElement(messenger.RenderAdaptiveCard(Card("Approved")));

        Assert.Equal(3, pending.GetProperty("actions").GetArrayLength());
        Assert.Equal("approve", pending.GetProperty("actions")[0].GetProperty("verb").GetString());
        Assert.Equal("reject", pending.GetProperty("actions")[1].GetProperty("data").GetProperty("action").GetString());
        Assert.Equal("Input.Text", pending.GetProperty("body")[2].GetProperty("type").GetString());
        Assert.Equal("Due", pending.GetProperty("body")[1].GetProperty("facts")[1].GetProperty("title").GetString());
        var open = Assert.Single(decided.GetProperty("actions").EnumerateArray());
        Assert.Equal("Action.OpenUrl", open.GetProperty("type").GetString());
        Assert.Equal("Approved", decided.GetProperty("body")[2].GetProperty("text").GetString());
    }

    [Fact]
    public void RenderPreview_LinksTheRecord()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer("{}"));

        var card = JsonSerializer.SerializeToElement(Messenger(provider).RenderPreview(new ChatPreview("Title", "Text", "https://erp.example.test/1")));

        Assert.Equal("Text", card.GetProperty("body")[1].GetProperty("text").GetString());
        Assert.Equal("https://erp.example.test/1", card.GetProperty("actions")[0].GetProperty("url").GetString());
    }

    private static Func<RecordedRequest, HttpResponseMessage> TeamsAnswers(HttpStatusCode status = HttpStatusCode.OK) =>
        request => request.Address.AbsolutePath switch
        {
            var p when p.EndsWith("/token", StringComparison.Ordinal) => ScriptedProviderHandler.Answer(/*lang=json,strict*/ """{"access_token":"bot-token"}"""),
            var p when p.EndsWith("/v3/conversations", StringComparison.Ordinal) => ScriptedProviderHandler.Answer(/*lang=json,strict*/ """{"id":"conv"}""", status),
            _ => ScriptedProviderHandler.Answer(/*lang=json,strict*/ """{"id":"act"}""", status),
        };

    private static WorkspaceConnection Slack() =>
        new(WorkspacePlatforms.Slack, "T1", new Dictionary<string, string>(StringComparer.Ordinal) { ["bot_access_token"] = "xoxb" });

    private static WorkspaceConnection Teams(string? serviceUrl)
    {
        var tokens = new Dictionary<string, string>(StringComparer.Ordinal);
        if (serviceUrl is not null)
        {
            tokens["service_url"] = serviceUrl;
        }

        return new WorkspaceConnection(WorkspacePlatforms.Teams, "tenant", tokens);
    }

    private static ApprovalCardContent Card(string? status = null) => new()
    {
        DeliveryId = Delivery,
        Title = "Invoice 7",
        Facts = [new ApprovalCardFact("Amount", "10"), new ApprovalCardFact("Due", "today")],
        Url = "https://erp.example.test/7",
        Status = status,
        CommentLabel = "Comment",
        ApproveLabel = "Approve",
        RejectLabel = "Reject",
        OpenLabel = "Open",
    };

    private static ChatMessenger Messenger(ScriptedProviderHandler provider, RecordingLogger<ChatMessenger>? logger = null) =>
        new(new WorkspaceProviderHttp(provider), Options.Create(WorkspaceSettings.Create()), logger ?? new RecordingLogger<ChatMessenger>());
}
