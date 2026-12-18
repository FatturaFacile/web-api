// <copyright file="TimeAuditEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>An entry of the tamper-evident history of the working time records.</summary>
public sealed record TimeAuditEntryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the user the record belongs to.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the kind of record.</summary>
    public string EntityType { get; init; } = string.Empty;

    /// <summary>Gets the record.</summary>
    public Guid? EntityId { get; init; }

    /// <summary>Gets what happened.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>Gets the values before.</summary>
    public JsonElement? Before { get; init; }

    /// <summary>Gets the values after.</summary>
    public JsonElement? After { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the user who acted.</summary>
    public Guid? ActorId { get; init; }

    /// <summary>Gets the name of the user who acted.</summary>
    public string ActorName { get; init; } = string.Empty;

    /// <summary>Gets the instant, in local time (Europe/Zurich).</summary>
    public string OccurredAt { get; init; } = string.Empty;

    /// <summary>Gets the hash of the entry.</summary>
    public string? RecordHash { get; init; }
}
