// <copyright file="GoogleAppOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The Google OAuth client of the installation.</summary>
public sealed class GoogleAppOptions
{
    /// <summary>Gets or sets the client identifier; blank means not available.</summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>Gets or sets the client secret.</summary>
    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>Gets or sets the consent page.</summary>
    public Uri AuthorizeUrl { get; set; } = new("https://accounts.google.com/o/oauth2/v2/auth");

    /// <summary>Gets or sets the token endpoint.</summary>
    public Uri TokenUrl { get; set; } = new("https://oauth2.googleapis.com/token");

    /// <summary>Gets or sets the Calendar API root.</summary>
    public Uri CalendarBaseUrl { get; set; } = new("https://www.googleapis.com/calendar/v3/");

    /// <summary>Gets or sets the signing keys.</summary>
    public Uri JwksUri { get; set; } = new("https://www.googleapis.com/oauth2/v3/certs");
}
