// <copyright file="DocumentAccessLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Deliveries;

/// <summary>An entry of the delivery proof.</summary>
public sealed record DocumentAccessLogDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the user who acted.</summary>
    public Guid? ActorUserId { get; init; }

    /// <summary>Gets the action.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>Gets the address.</summary>
    public string? IpAddress { get; init; }

    /// <summary>Gets the user agent.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Gets when it happened.</summary>
    public DateTime OccurredAt { get; init; }
}
