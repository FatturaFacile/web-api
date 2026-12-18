// <copyright file="AttKioskTokenDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>A newly issued terminal token: the secret is visible only in this response.</summary>
public sealed record AttKioskTokenDto
{
    /// <summary>Gets the site.</summary>
    public AttSiteDto Site { get; init; } = new();

    /// <summary>Gets the token, "&lt;site id&gt;.&lt;secret&gt;".</summary>
    public string KioskToken { get; init; } = string.Empty;
}
