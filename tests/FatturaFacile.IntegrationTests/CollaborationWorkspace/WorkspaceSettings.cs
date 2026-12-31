// <copyright file="WorkspaceSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollaborationWorkspace;

namespace FatturaFacile.IntegrationTests.CollaborationWorkspace;

/// <summary>Applications that point at addresses only a scripted provider answers.</summary>
public static class WorkspaceSettings
{
    /// <summary>Creates the settings.</summary>
    /// <returns>A new instance the caller may change.</returns>
    public static CollaborationWorkspaceOptions Create() => new()
    {
        RedirectUri = new Uri("https://erp.example.test/callback"),
        Slack = new SlackAppOptions
        {
            ClientId = "slack-client",
            ClientSecret = "s",
            SigningSecret = "signing",
            ApiBaseUrl = new Uri("https://slack.example.test/api/"),
            OpenIdTokenUrl = new Uri("https://slack.example.test/openid/token"),
            JwksUri = new Uri("https://slack.example.test/openid/keys"),
        },
        Teams = new MicrosoftAppOptions
        {
            ClientId = "ms-client",
            ClientSecret = "s",
            LoginBaseUrl = new Uri("https://login.example.test/"),
            GraphBaseUrl = new Uri("https://graph.example.test/v1.0/"),
            ServiceUrl = new Uri("https://bot.example.test/teams/"),
            BotOpenIdMetadataUrl = new Uri("https://bot.example.test/openid"),
            BotIssuer = "https://api.botframework.com",
        },
        Google = new GoogleAppOptions
        {
            ClientId = "google-client",
            ClientSecret = "s",
            TokenUrl = new Uri("https://google.example.test/token"),
            CalendarBaseUrl = new Uri("https://calendar.example.test/v3/"),
            JwksUri = new Uri("https://google.example.test/keys"),
        },
    };
}
