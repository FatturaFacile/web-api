// <copyright file="PreservationAccessLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>A line of the access log of the preservation archive.</summary>
public sealed record PreservationAccessLogDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the package the access was about.</summary>
    public Guid? PackageId { get; init; }

    /// <summary>Gets who acted.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the action.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>Gets the address the request came from.</summary>
    public string? IpAddress { get; init; }

    /// <summary>Gets what was asked.</summary>
    public JsonElement Details { get; init; }

    /// <summary>Gets when the access happened.</summary>
    public DateTime? CreatedAt { get; init; }
}
