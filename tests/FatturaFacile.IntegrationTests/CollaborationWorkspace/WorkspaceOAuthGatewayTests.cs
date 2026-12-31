// <copyright file="WorkspaceOAuthGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Infrastructure.CollaborationWorkspace;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.CollaborationWorkspace;

/// <summary>The redemption of authorisation codes against a scripted provider and signed identity tokens.</summary>
public sealed class WorkspaceOAuthGatewayTests
{
    private const string Nonce = "nonce-1";

    private const string Directory = "11111111-1111-1111-1111-111111111111";

    private const string MicrosoftIssuer = "https://login.example.test/" + Directory + "/v2.0";

    private const string GoogleIssuer = "https://accounts.google.com";

    [Theory]
    [InlineData(OAuthPurposes.Workspace, "email", "Acme")]
    [InlineData(OAuthPurposes.Identity, "preferred_username", null)]
    [InlineData(OAuthPurposes.Identity, "upn", null)]
    [InlineData(OAuthPurposes.Identity, "other", null)]
    public async Task Microsoft_ReadsTheDirectoryAndThePerson(string purpose, string emailClaim, string? organization)
    {
        using var minter = new IdentityTokenMinter();
        var claims = MicrosoftClaims();
        claims[emailClaim] = "anna@acme.example";
        var token = minter.Sign(MicrosoftIssuer, "ms-client", claims);
        using var provider = new ScriptedProviderHandler(MicrosoftAnswers(minter, token, /*lang=json,strict*/ """{"value":[{"displayName":"Acme"}]}"""));

        var result = await Gateway(provider).ExchangeAsync(Exchange(WorkspacePlatforms.Teams, purpose), CancellationToken.None);

        Assert.Equal(Directory, result!.WorkspaceId);
        Assert.Equal("person", result.ExternalUserId);
        Assert.Equal(organization, result.WorkspaceName);
        Assert.Equal(string.Equals(emailClaim, "other", StringComparison.Ordinal) ? null : "anna@acme.example", result.ExternalEmail);
        var form = provider.Requests[0].Form();
        Assert.Equal("authorization_code", form["grant_type"]);
        Assert.Equal("code-1", form["code"]);
        Assert.Equal("https://erp.example.test/callback", form["redirect_uri"]);
        Assert.Contains("Calendars.ReadWrite", form["scope"], StringComparison.Ordinal);
        if (string.Equals(purpose, OAuthPurposes.Workspace, StringComparison.Ordinal))
        {
            Assert.Equal("https://bot.example.test/teams/", result.WorkspaceTokens["service_url"]);
            Assert.Empty(result.UserTokens);
        }
        else
        {
            Assert.Empty(result.WorkspaceTokens);
            Assert.Equal("access", result.UserTokens["access_token"]);
            Assert.Equal("refresh", result.UserTokens["refresh_token"]);
            var expires = DateTime.Parse(result.UserTokens["expires_at"], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            Assert.InRange(expires, DateTime.UtcNow.AddMinutes(-5), DateTime.UtcNow.AddSeconds(120));
        }
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData(/*lang=json,strict*/ """{"value":"none"}""")]
    [InlineData(/*lang=json,strict*/ """{"value":[]}""")]
    public async Task Microsoft_WithoutAnOrganization_HasNoName(string organization)
    {
        using var minter = new IdentityTokenMinter();
        var token = minter.Sign(MicrosoftIssuer, "ms-client", MicrosoftClaims());
        using var provider = new ScriptedProviderHandler(MicrosoftAnswers(minter, token, organization));

        var result = await Gateway(provider).ExchangeAsync(Exchange(WorkspacePlatforms.Teams, OAuthPurposes.Workspace), CancellationToken.None);

        Assert.Equal(Directory, result!.WorkspaceId);
        Assert.Null(result.WorkspaceName);
    }

    [Theory]
    [InlineData("tid", null)]
    [InlineData("tid", "")]
    [InlineData("oid", null)]
    [InlineData("oid", "")]
    public async Task Microsoft_WithoutDirectoryOrPerson_IsRefused(string claim, string? value)
    {
        using var minter = new IdentityTokenMinter();
        var claims = MicrosoftClaims();
        _ = claims.Remove(claim);
        if (value is not null)
        {
            claims[claim] = value;
        }

        using var provider = new ScriptedProviderHandler(MicrosoftAnswers(minter, minter.Sign(MicrosoftIssuer, "ms-client", claims), "{}"));

        var result = await Gateway(provider).ExchangeAsync(Exchange(WorkspacePlatforms.Teams, OAuthPurposes.Identity), CancellationToken.None);

        Assert.Null(result);
    }

    [Theory]
    [InlineData("https://login.example.test/common/v2.0", "ms-client", Nonce)]
    [InlineData(MicrosoftIssuer, "someone", Nonce)]
    [InlineData(MicrosoftIssuer, "ms-client", "other")]
    public async Task Microsoft_UntrustworthyToken_IsRefused(string issuer, string audience, string nonce)
    {
        using var minter = new IdentityTokenMinter();
        var claims = MicrosoftClaims();
        claims["nonce"] = nonce;
        using var provider = new ScriptedProviderHandler(MicrosoftAnswers(minter, minter.Sign(issuer, audience, claims), "{}"));

        var result = await Gateway(provider).ExchangeAsync(Exchange(WorkspacePlatforms.Teams, OAuthPurposes.Identity), CancellationToken.None);

        Assert.Null(result);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, /*lang=json,strict*/ """{"access_token":"access"}""")]
    [InlineData(HttpStatusCode.OK, "{}")]
    public async Task Microsoft_RefusedCode_YieldsNothing(HttpStatusCode status, string answer)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(answer, status));

        var result = await Gateway(provider).ExchangeAsync(Exchange(WorkspacePlatforms.Teams, OAuthPurposes.Identity), CancellationToken.None);

        Assert.Null(result);
        _ = Assert.Single(provider.Requests);
    }

    [Theory]
    [InlineData(null, HttpStatusCode.OK, "{}", 1)]
    [InlineData("", HttpStatusCode.OK, "{}", 1)]
    [InlineData("a.b.c", HttpStatusCode.ServiceUnavailable, "{}", 2)]
    [InlineData("a.b.c", HttpStatusCode.OK, "[]", 2)]
    [InlineData("a.b.c", HttpStatusCode.OK, /*lang=json,strict*/ """{"keys":"broken"}""", 2)]
    [InlineData("a.b.c", HttpStatusCode.OK, /*lang=json,strict*/ """{"keys":[]}""", 2)]
    public async Task Google_WithoutAVerifiableToken_IsRefused(string? idToken, HttpStatusCode keysStatus, string keys, int requests)
    {
        var answer = JsonSerializer.Serialize(new { access_token = "access", id_token = idToken });
        using var provider = new ScriptedProviderHandler(request => request.Method == HttpMethod.Post
            ? ScriptedProviderHandler.Answer(answer)
            : ScriptedProviderHandler.Answer(keys, keysStatus));

        var result = await Gateway(provider).ExchangeAsync(Exchange(WorkspacePlatforms.Google, OAuthPurposes.Identity), CancellationToken.None);

        Assert.Null(result);
        Assert.Equal(requests, provider.Requests.Count);
    }

    [Theory]
    [InlineData(GoogleIssuer, OAuthPurposes.Identity, true, "anna@acme.example")]
    [InlineData("accounts.google.com", OAuthPurposes.Workspace, false, null)]
    public async Task Google_AcceptsACompanyAccount(string issuer, string purpose, bool verified, string? email)
    {
        using var minter = new IdentityTokenMinter();
        var claims = GoogleClaims();
        claims["email_verified"] = verified;
        using var provider = new ScriptedProviderHandler(GoogleAnswers(minter, minter.Sign(issuer, "google-client", claims)));

        var result = await Gateway(provider).ExchangeAsync(Exchange(WorkspacePlatforms.Google, purpose), CancellationToken.None);

        Assert.Equal("acme.example", result!.WorkspaceId);
        Assert.Equal("acme.example", result.WorkspaceName);
        Assert.Equal("42", result.ExternalUserId);
        Assert.Equal(email, result.ExternalEmail);
        Assert.Equal(string.Equals(purpose, OAuthPurposes.Identity, StringComparison.Ordinal), result.UserTokens.ContainsKey("access_token"));
        Assert.Equal("https://google.example.test/token", provider.Requests[0].Address.AbsoluteUri);
        Assert.Equal("https://google.example.test/keys", provider.Requests[1].Address.AbsoluteUri);
    }

    [Fact]
    public async Task Google_WithoutAnEmailVerification_WithholdsTheEmail()
    {
        using var minter = new IdentityTokenMinter();
        using var provider = new ScriptedProviderHandler(GoogleAnswers(minter, minter.Sign(GoogleIssuer, "google-client", GoogleClaims())));

        var result = await Gateway(provider).ExchangeAsync(Exchange(WorkspacePlatforms.Google, OAuthPurposes.Identity), CancellationToken.None);

        Assert.Null(result!.ExternalEmail);
    }

    [Theory]
    [InlineData(null, GoogleIssuer)]
    [InlineData("", GoogleIssuer)]
    [InlineData("acme.example", "https://evil.example.test")]
    public async Task Google_ConsumerAccountOrForeignIssuer_IsRefused(string? hosted, string issuer)
    {
        using var minter = new IdentityTokenMinter();
        var claims = GoogleClaims();
        _ = claims.Remove("hd");
        if (hosted is not null)
        {
            claims["hd"] = hosted;
        }

        using var provider = new ScriptedProviderHandler(GoogleAnswers(minter, minter.Sign(issuer, "google-client", claims)));

        var result = await Gateway(provider).ExchangeAsync(Exchange(WorkspacePlatforms.Google, OAuthPurposes.Identity), CancellationToken.None);

        Assert.Null(result);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, /*lang=json,strict*/ """{"access_token":"access"}""")]
    [InlineData(HttpStatusCode.OK, "{}")]
    public async Task Google_RefusedCode_YieldsNothing(HttpStatusCode status, string answer)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(answer, status));

        var result = await Gateway(provider).ExchangeAsync(Exchange(WorkspacePlatforms.Google, OAuthPurposes.Identity), CancellationToken.None);

        Assert.Null(result);
        _ = Assert.Single(provider.Requests);
    }

    [Fact]
    public async Task SlackWorkspace_KeepsTheBotToken()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(
            /*lang=json,strict*/ """{"ok":true,"access_token":"xoxb","scope":"chat:write","bot_user_id":"B","team":{"id":"T1","name":"Acme"},"authed_user":{"id":"U"}}"""));

        var result = await Gateway(provider).ExchangeAsync(Exchange(WorkspacePlatforms.Slack, OAuthPurposes.Workspace), CancellationToken.None);

        Assert.Equal("T1", result!.WorkspaceId);
        Assert.Equal("Acme", result.WorkspaceName);
        Assert.Equal("B", result.BotUserId);
        Assert.Equal("U", result.ExternalUserId);
        Assert.Equal("xoxb", result.WorkspaceTokens["bot_access_token"]);
        Assert.Equal("chat:write", result.WorkspaceTokens["bot_scopes"]);
        var request = Assert.Single(provider.Requests);
        Assert.Equal("https://slack.example.test/api/oauth.v2.access", request.Address.AbsoluteUri);
        Assert.False(request.Form().ContainsKey("grant_type"));
    }

    [Fact]
    public async Task SlackWorkspace_WithOnlyTheRequiredMembers_IsAccepted()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(
            /*lang=json,strict*/ """{"ok":true,"access_token":"xoxb","team":{"id":"T1"}}"""));

        var result = await Gateway(provider).ExchangeAsync(Exchange(WorkspacePlatforms.Slack, OAuthPurposes.Workspace), CancellationToken.None);

        Assert.Null(result!.WorkspaceName);
        Assert.Null(result.BotUserId);
        Assert.Null(result.ExternalUserId);
        Assert.False(result.WorkspaceTokens.ContainsKey("bot_scopes"));
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData(/*lang=json,strict*/ """{"ok":false,"access_token":"xoxb","team":{"id":"T1"}}""")]
    [InlineData(/*lang=json,strict*/ """{"ok":true,"team":{"id":"T1"}}""")]
    [InlineData(/*lang=json,strict*/ """{"ok":true,"access_token":"xoxb"}""")]
    [InlineData(/*lang=json,strict*/ """{"ok":true,"access_token":"xoxb","team":{}}""")]
    public async Task SlackWorkspace_IncompleteAnswer_IsRefused(string answer)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(answer));

        var result = await Gateway(provider).ExchangeAsync(Exchange(WorkspacePlatforms.Slack, OAuthPurposes.Workspace), CancellationToken.None);

        Assert.Null(result);
    }

    [Theory]
    [InlineData(true, "T9", "U9")]
    [InlineData(false, "", "subject")]
    public async Task SlackIdentity_ReadsTheSignedClaims(bool slackClaims, string workspace, string user)
    {
        using var minter = new IdentityTokenMinter();
        var claims = new Dictionary<string, object>(StringComparer.Ordinal) { ["sub"] = "subject", ["nonce"] = Nonce, ["email"] = "anna@acme.example" };
        if (slackClaims)
        {
            claims["https://slack.com/team_id"] = "T9";
            claims["https://slack.com/team_name"] = "Acme";
            claims["https://slack.com/user_id"] = "U9";
        }

        using var provider = new ScriptedProviderHandler(SlackAnswers(minter, minter.Sign("https://slack.com", "slack-client", claims)));

        var result = await Gateway(provider).ExchangeAsync(Exchange(WorkspacePlatforms.Slack, OAuthPurposes.Identity), CancellationToken.None);

        Assert.Equal(workspace, result!.WorkspaceId);
        Assert.Equal(slackClaims ? "Acme" : null, result.WorkspaceName);
        Assert.Equal(user, result.ExternalUserId);
        Assert.Equal("anna@acme.example", result.ExternalEmail);
        Assert.Equal("authorization_code", provider.Requests[0].Form()["grant_type"]);
        Assert.Equal("https://slack.example.test/openid/token", provider.Requests[0].Address.AbsoluteUri);
    }

    [Fact]
    public async Task SlackIdentity_ForeignIssuer_IsRefused()
    {
        using var minter = new IdentityTokenMinter();
        var claims = new Dictionary<string, object>(StringComparer.Ordinal) { ["sub"] = "subject", ["nonce"] = Nonce };
        using var provider = new ScriptedProviderHandler(SlackAnswers(minter, minter.Sign("https://evil.example.test", "slack-client", claims)));

        var result = await Gateway(provider).ExchangeAsync(Exchange(WorkspacePlatforms.Slack, OAuthPurposes.Identity), CancellationToken.None);

        Assert.Null(result);
    }

    private static WorkspaceOAuthExchange Exchange(string platform, string purpose) => new(platform, purpose, "code-1", Nonce);

    private static Dictionary<string, object> MicrosoftClaims() =>
        new(StringComparer.Ordinal) { ["tid"] = Directory, ["oid"] = "person", ["nonce"] = Nonce };

    private static Dictionary<string, object> GoogleClaims() =>
        new(StringComparer.Ordinal) { ["sub"] = "42", ["hd"] = "acme.example", ["nonce"] = Nonce, ["email"] = "anna@acme.example" };

    private static string TokenAnswer(string idToken) =>
        JsonSerializer.Serialize(new { access_token = "access", refresh_token = "refresh", expires_in = 60, id_token = idToken });

    private static Func<RecordedRequest, HttpResponseMessage> MicrosoftAnswers(IdentityTokenMinter minter, string idToken, string organization) =>
        request => request.Address.AbsolutePath switch
        {
            var p when p.EndsWith("/token", StringComparison.Ordinal) => ScriptedProviderHandler.Answer(TokenAnswer(idToken)),
            var p when p.EndsWith("/keys", StringComparison.Ordinal) => ScriptedProviderHandler.Answer(minter.KeySet),
            _ => ScriptedProviderHandler.Answer(organization),
        };

    private static Func<RecordedRequest, HttpResponseMessage> GoogleAnswers(IdentityTokenMinter minter, string idToken) =>
        request => ScriptedProviderHandler.Answer(request.Method == HttpMethod.Post ? TokenAnswer(idToken) : minter.KeySet);

    private static Func<RecordedRequest, HttpResponseMessage> SlackAnswers(IdentityTokenMinter minter, string idToken) => GoogleAnswers(minter, idToken);

    private static WorkspaceOAuthGateway Gateway(ScriptedProviderHandler provider) =>
        new(new WorkspaceProviderHttp(provider), Options.Create(WorkspaceSettings.Create()));
}
