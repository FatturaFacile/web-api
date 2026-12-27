// <copyright file="WorkspaceOAuthGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Domain.CollaborationWorkspace;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace FatturaFacile.Infrastructure.CollaborationWorkspace;

/// <summary>
/// Redeems the authorisation codes of the three platforms. Identity tokens are accepted only when signed with RS256 by a
/// published key, for this application, by the expected issuer, unexpired and carrying the nonce of the consent.
/// </summary>
/// <param name="http">The provider calls.</param>
/// <param name="options">The applications of the installation.</param>
public sealed class WorkspaceOAuthGateway(WorkspaceProviderHttp http, IOptions<CollaborationWorkspaceOptions> options) : IWorkspaceOAuthGateway
{
    private const string MicrosoftScopes = "openid profile email offline_access User.Read Calendars.ReadWrite";

    /// <inheritdoc/>
    public Task<WorkspaceOAuthResult?> ExchangeAsync(WorkspaceOAuthExchange exchange, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(exchange);
        return exchange.Platform switch
        {
            WorkspacePlatforms.Teams => MicrosoftAsync(exchange, cancellationToken),
            WorkspacePlatforms.Slack => SlackAsync(exchange, cancellationToken),
            _ => GoogleAsync(exchange, cancellationToken),
        };
    }

    private static WorkspaceOAuthResult? SlackWorkspace(JsonElement body)
    {
        if (body.ValueKind != JsonValueKind.Object || !body.TryGetProperty("ok", out var ok) || ok.ValueKind != JsonValueKind.True)
        {
            return null;
        }

        var botToken = WorkspaceProviderHttp.Text(body, "access_token");
        var teamId = body.TryGetProperty("team", out var team) ? WorkspaceProviderHttp.Text(team, "id") : null;
        var installer = body.TryGetProperty("authed_user", out var user) ? WorkspaceProviderHttp.Text(user, "id") : null;
        return botToken is null || teamId is null
            ? null
            : new WorkspaceOAuthResult
            {
                WorkspaceId = teamId,
                WorkspaceName = WorkspaceProviderHttp.Text(team, "name"),
                BotUserId = WorkspaceProviderHttp.Text(body, "bot_user_id"),
                ExternalUserId = installer,
                WorkspaceTokens = Tokens(("bot_access_token", botToken), ("bot_scopes", WorkspaceProviderHttp.Text(body, "scope"))),
            };
    }

    private static Dictionary<string, string> Tokens(params (string Key, string? Value)[] values) =>
        values.Where(v => !string.IsNullOrEmpty(v.Value)).ToDictionary(v => v.Key, v => v.Value!, StringComparer.Ordinal);

    private static Dictionary<string, string> UserTokens(JsonElement body)
    {
        var seconds = body.TryGetProperty("expires_in", out var value) && value.ValueKind == JsonValueKind.Number ? value.GetInt32() : 3600;
        return Tokens(
            ("access_token", WorkspaceProviderHttp.Text(body, "access_token")),
            ("refresh_token", WorkspaceProviderHttp.Text(body, "refresh_token")),
            ("expires_at", DateTime.UtcNow.AddSeconds(seconds).ToString("O", System.Globalization.CultureInfo.InvariantCulture)));
    }

    private static string? Claim(JsonWebToken token, string name) => token.TryGetPayloadValue<string>(name, out var value) ? value : null;

    private static Dictionary<string, string> Form(WorkspaceOAuthExchange exchange, string redirectUri, string clientId, string clientSecret) =>
        new(StringComparer.Ordinal)
        {
            ["grant_type"] = "authorization_code",
            ["code"] = exchange.Code,
            ["redirect_uri"] = redirectUri,
            ["client_id"] = clientId,
            ["client_secret"] = clientSecret,
        };

    private async Task<JsonWebToken?> VerifyAsync(string? idToken, Uri jwksUri, string audience, Func<string, bool> issuerAccepted, string nonce, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(idToken))
        {
            return null;
        }

        var (status, body) = await http.ReadAsync(jwksUri, bearer: null, cancellationToken).ConfigureAwait(false);
        if (status != 200 || body.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        JsonWebKeySet keys;
        try
        {
            keys = new JsonWebKeySet(body.GetRawText());
        }
        catch (ArgumentException)
        {
            return null;
        }

        var parameters = new TokenValidationParameters
        {
            IssuerValidator = (issuer, _, _) => issuerAccepted(issuer) ? issuer : throw new SecurityTokenInvalidIssuerException("Unexpected issuer."),
            ValidAudience = audience,
            IssuerSigningKeys = keys.GetSigningKeys(),
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
            RequireSignedTokens = true,
            RequireExpirationTime = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(5),
        };
        var result = await new JsonWebTokenHandler().ValidateTokenAsync(idToken, parameters).ConfigureAwait(false);
        return result.IsValid && result.SecurityToken is JsonWebToken token && string.Equals(Claim(token, "nonce"), nonce, StringComparison.Ordinal)
            ? token
            : null;
    }

    private async Task<WorkspaceOAuthResult?> MicrosoftAsync(WorkspaceOAuthExchange exchange, CancellationToken cancellationToken)
    {
        var app = options.Value.Teams;
        var login = app.LoginBaseUrl.AbsoluteUri.TrimEnd('/');
        var form = Form(exchange, options.Value.RedirectUri.AbsoluteUri, app.ClientId, app.ClientSecret);
        form["scope"] = MicrosoftScopes;
        var (status, body) = await http.SubmitAsync(WorkspaceProviderHttp.Join(app.LoginBaseUrl, "organizations/oauth2/v2.0/token"), form, cancellationToken).ConfigureAwait(false);
        var accessToken = WorkspaceProviderHttp.Text(body, "access_token");
        if (status != 200 || accessToken is null)
        {
            return null;
        }

        var issuer = new Regex("^" + Regex.Escape(login) + "/[0-9a-fA-F-]{36}/v2\\.0$", RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(1));
        var token = await VerifyAsync(
            WorkspaceProviderHttp.Text(body, "id_token"),
            WorkspaceProviderHttp.Join(app.LoginBaseUrl, "common/discovery/v2.0/keys"),
            app.ClientId,
            issuer.IsMatch,
            exchange.Nonce,
            cancellationToken).ConfigureAwait(false);
        if (token is null || Claim(token, "tid") is not { Length: > 0 } directory || Claim(token, "oid") is not { Length: > 0 } person)
        {
            return null;
        }

        var workspace = string.Equals(exchange.Purpose, OAuthPurposes.Workspace, StringComparison.Ordinal);
        return new WorkspaceOAuthResult
        {
            WorkspaceId = directory,
            WorkspaceName = workspace ? await OrganizationNameAsync(app.GraphBaseUrl, accessToken, cancellationToken).ConfigureAwait(false) : null,
            ExternalUserId = person,
            ExternalEmail = Claim(token, "email") ?? Claim(token, "preferred_username") ?? Claim(token, "upn"),
            WorkspaceTokens = workspace ? Tokens(("service_url", app.ServiceUrl.AbsoluteUri)) : Tokens(),
            UserTokens = workspace ? Tokens() : UserTokens(body),
        };
    }

    private async Task<string?> OrganizationNameAsync(Uri graph, string accessToken, CancellationToken cancellationToken)
    {
        var (_, body) = await http.ReadAsync(WorkspaceProviderHttp.Join(graph, "organization?$select=displayName"), accessToken, cancellationToken).ConfigureAwait(false);
        var list = body.ValueKind == JsonValueKind.Object && body.TryGetProperty("value", out var value) ? value : default;
        return list.ValueKind == JsonValueKind.Array && list.GetArrayLength() > 0
            ? WorkspaceProviderHttp.Text(list[0], "displayName")
            : null;
    }

    private async Task<WorkspaceOAuthResult?> SlackAsync(WorkspaceOAuthExchange exchange, CancellationToken cancellationToken)
    {
        var app = options.Value.Slack;
        var form = Form(exchange, options.Value.RedirectUri.AbsoluteUri, app.ClientId, app.ClientSecret);
        if (string.Equals(exchange.Purpose, OAuthPurposes.Workspace, StringComparison.Ordinal))
        {
            _ = form.Remove("grant_type");
            var (_, body) = await http.SubmitAsync(WorkspaceProviderHttp.Join(app.ApiBaseUrl, "oauth.v2.access"), form, cancellationToken).ConfigureAwait(false);
            return SlackWorkspace(body);
        }

        var (_, answer) = await http.SubmitAsync(app.OpenIdTokenUrl, form, cancellationToken).ConfigureAwait(false);
        var token = await VerifyAsync(
            WorkspaceProviderHttp.Text(answer, "id_token"),
            app.JwksUri,
            app.ClientId,
            issuer => string.Equals(issuer, "https://slack.com", StringComparison.Ordinal),
            exchange.Nonce,
            cancellationToken).ConfigureAwait(false);
        return token is null
            ? null
            : new WorkspaceOAuthResult
            {
                WorkspaceId = Claim(token, "https://slack.com/team_id") ?? string.Empty,
                WorkspaceName = Claim(token, "https://slack.com/team_name"),
                ExternalUserId = Claim(token, "https://slack.com/user_id") ?? token.Subject,
                ExternalEmail = Claim(token, "email"),
            };
    }

    private async Task<WorkspaceOAuthResult?> GoogleAsync(WorkspaceOAuthExchange exchange, CancellationToken cancellationToken)
    {
        var app = options.Value.Google;
        var (status, body) = await http.SubmitAsync(app.TokenUrl, Form(exchange, options.Value.RedirectUri.AbsoluteUri, app.ClientId, app.ClientSecret), cancellationToken).ConfigureAwait(false);
        if (status != 200 || WorkspaceProviderHttp.Text(body, "access_token") is null)
        {
            return null;
        }

        var token = await VerifyAsync(
            WorkspaceProviderHttp.Text(body, "id_token"),
            app.JwksUri,
            app.ClientId,
            issuer => string.Equals(issuer, "https://accounts.google.com", StringComparison.Ordinal) || string.Equals(issuer, "accounts.google.com", StringComparison.Ordinal),
            exchange.Nonce,
            cancellationToken).ConfigureAwait(false);

        // A consumer account has no hosted domain and cannot stand for a company.
        if (token is null || Claim(token, "hd") is not { Length: > 0 } hosted)
        {
            return null;
        }

        var domain = hosted.Trim();
        var verified = token.TryGetPayloadValue<bool>("email_verified", out var flag) && flag;
        return new WorkspaceOAuthResult
        {
            WorkspaceId = domain,
            WorkspaceName = domain,
            ExternalUserId = token.Subject,
            ExternalEmail = verified ? Claim(token, "email") : null,
            UserTokens = string.Equals(exchange.Purpose, OAuthPurposes.Identity, StringComparison.Ordinal) ? UserTokens(body) : Tokens(),
        };
    }
}
