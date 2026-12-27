// <copyright file="WorkspaceAuthorizeUrls.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Builds the consent addresses of the platforms.</summary>
/// <param name="options">The applications of the installation.</param>
public sealed class WorkspaceAuthorizeUrls(IOptions<CollaborationWorkspaceOptions> options)
{
    private const string MicrosoftScopes = "openid profile email offline_access User.Read Calendars.ReadWrite";

    private const string SlackBotScopes = "chat:write,im:write,channels:read,groups:read,app_mentions:read,im:history,links:read,links:write,users:read,users:read.email";

    private const string SlackIdentityScopes = "openid email profile";

    private const string GoogleScopes = "openid email profile https://www.googleapis.com/auth/calendar";

    /// <summary>Gets the address the providers send the browser back to.</summary>
    public string RedirectUri => options.Value.RedirectUri.AbsoluteUri;

    /// <summary>Determines whether the installation has an application on the platform.</summary>
    /// <param name="platform">The platform.</param>
    /// <returns>True when a client identifier is set.</returns>
    public bool IsConfigured(string platform) => !string.IsNullOrWhiteSpace(platform switch
    {
        WorkspacePlatforms.Teams => options.Value.Teams.ClientId,
        WorkspacePlatforms.Slack => options.Value.Slack.ClientId,
        WorkspacePlatforms.Google => options.Value.Google.ClientId,
        _ => null,
    });

    /// <summary>Builds the consent address.</summary>
    /// <param name="platform">The platform.</param>
    /// <param name="purpose">The purpose (<see cref="OAuthPurposes"/>).</param>
    /// <param name="state">The anti CSRF value.</param>
    /// <param name="nonce">The value the identity token must repeat.</param>
    /// <returns>The address.</returns>
    public string Build(string platform, string purpose, string state, string nonce)
    {
        var workspace = string.Equals(purpose, OAuthPurposes.Workspace, StringComparison.Ordinal);
        var settings = options.Value;
        return platform switch
        {
            WorkspacePlatforms.Teams => Address(
                new Uri(settings.Teams.LoginBaseUrl, "organizations/oauth2/v2.0/authorize"),
                ("client_id", settings.Teams.ClientId),
                ("response_type", "code"),
                ("redirect_uri", RedirectUri),
                ("response_mode", "query"),
                ("scope", MicrosoftScopes),
                ("state", state),
                ("nonce", nonce),
                ("prompt", workspace ? "consent" : "select_account")),
            WorkspacePlatforms.Slack when workspace => Address(
                settings.Slack.AuthorizeUrl,
                ("client_id", settings.Slack.ClientId),
                ("scope", SlackBotScopes),
                ("redirect_uri", RedirectUri),
                ("state", state)),
            WorkspacePlatforms.Slack => Address(
                settings.Slack.OpenIdAuthorizeUrl,
                ("response_type", "code"),
                ("client_id", settings.Slack.ClientId),
                ("scope", SlackIdentityScopes),
                ("redirect_uri", RedirectUri),
                ("state", state),
                ("nonce", nonce)),
            _ => Address(
                settings.Google.AuthorizeUrl,
                ("client_id", settings.Google.ClientId),
                ("redirect_uri", RedirectUri),
                ("response_type", "code"),
                ("scope", GoogleScopes),
                ("access_type", "offline"),
                ("prompt", "consent"),
                ("include_granted_scopes", "true"),
                ("state", state),
                ("nonce", nonce)),
        };
    }

    private static string Address(Uri endpoint, params (string Name, string Value)[] query) =>
        endpoint.AbsoluteUri + "?" + string.Join('&', query.Select(p => p.Name + "=" + Uri.EscapeDataString(p.Value)));
}
