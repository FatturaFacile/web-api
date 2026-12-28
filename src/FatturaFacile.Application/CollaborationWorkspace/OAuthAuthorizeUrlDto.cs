// <copyright file="OAuthAuthorizeUrlDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The consent to send the browser to.</summary>
public sealed record OAuthAuthorizeUrlDto
{
    /// <summary>Gets the address of the provider.</summary>
    public string AuthorizeUrl { get; init; } = string.Empty;

    /// <summary>Gets the anti CSRF value to send back.</summary>
    public string State { get; init; } = string.Empty;

    /// <summary>Gets the address the provider returns to.</summary>
    public string RedirectUri { get; init; } = string.Empty;
}
