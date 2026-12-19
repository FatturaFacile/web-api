// <copyright file="ExpenseClaimAuditDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>An entry of the history of an expense report.</summary>
public sealed record ExpenseClaimAuditDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the action.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>Gets the line the entry is about.</summary>
    public Guid? ExpenseLineId { get; init; }

    /// <summary>Gets the status before the action.</summary>
    public string? FromStatus { get; init; }

    /// <summary>Gets the status after the action.</summary>
    public string? ToStatus { get; init; }

    /// <summary>Gets who did it.</summary>
    public Guid? ActorId { get; init; }

    /// <summary>Gets the details of the action.</summary>
    public IReadOnlyDictionary<string, JsonElement> Payload { get; init; } = new Dictionary<string, JsonElement>(StringComparer.Ordinal);

    /// <summary>Gets when the action happened.</summary>
    public DateTime? CreatedAt { get; init; }
}
