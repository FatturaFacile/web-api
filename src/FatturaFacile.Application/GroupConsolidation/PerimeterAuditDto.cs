// <copyright file="PerimeterAuditDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>An entry of the audit trail.</summary>
public sealed record PerimeterAuditDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the action code.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>Gets the user.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the name of the user.</summary>
    public string? UserName { get; init; }

    /// <summary>Gets the details.</summary>
    public JsonElement? Payload { get; init; }

    /// <summary>Gets when it happened.</summary>
    public DateTime? CreatedAt { get; init; }
}
