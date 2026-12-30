// <copyright file="MicrosoftAppOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The Microsoft Entra and Bot Framework application of the installation.</summary>
public sealed class MicrosoftAppOptions
{
    /// <summary>Gets or sets the client identifier; blank means not available.</summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>Gets or sets the client secret.</summary>
    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>Gets or sets the OpenID metadata that lists the signing keys of the Bot Framework.</summary>
    public Uri BotOpenIdMetadataUrl { get; set; } = new("https://login.botframework.com/v1/.well-known/openidconfiguration");

    /// <summary>Gets or sets the issuer of the Bot Framework tokens.</summary>
    public string BotIssuer { get; set; } = "https://api.botframework.com";

    /// <summary>Gets or sets the sign-in root.</summary>
    public Uri LoginBaseUrl { get; set; } = new("https://login.microsoftonline.com/");

    /// <summary>Gets or sets the Graph root.</summary>
    public Uri GraphBaseUrl { get; set; } = new("https://graph.microsoft.com/v1.0/");

    /// <summary>Gets or sets the scope of the bot token.</summary>
    public string BotTokenScope { get; set; } = "https://api.botframework.com/.default";

    /// <summary>Gets or sets the Bot Framework service address kept for a connected Teams tenant.</summary>
    public Uri ServiceUrl { get; set; } = new("https://smba.trafficmanager.net/teams/");
}
