// <copyright file="SlackAppOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The Slack app of the installation.</summary>
public sealed class SlackAppOptions
{
    /// <summary>Gets or sets the client identifier; blank means not available.</summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>Gets or sets the client secret.</summary>
    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>Gets or sets the secret Slack signs its callbacks with; blank refuses them all.</summary>
    public string SigningSecret { get; set; } = string.Empty;

    /// <summary>Gets or sets the Web API root.</summary>
    public Uri ApiBaseUrl { get; set; } = new("https://slack.com/api/");

    /// <summary>Gets or sets the consent page of a workspace.</summary>
    public Uri AuthorizeUrl { get; set; } = new("https://slack.com/oauth/v2/authorize");

    /// <summary>Gets or sets the consent page of a personal sign-in.</summary>
    public Uri OpenIdAuthorizeUrl { get; set; } = new("https://slack.com/openid/connect/authorize");

    /// <summary>Gets or sets the token endpoint of a personal sign-in.</summary>
    public Uri OpenIdTokenUrl { get; set; } = new("https://slack.com/api/openid.connect.token");

    /// <summary>Gets or sets the signing keys.</summary>
    public Uri JwksUri { get; set; } = new("https://slack.com/openid/connect/keys");
}
