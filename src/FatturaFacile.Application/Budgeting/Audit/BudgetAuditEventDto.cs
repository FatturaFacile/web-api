// <copyright file="BudgetAuditEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Budgeting.Audit;

/// <summary>One entry of the audit trail.</summary>
public sealed record BudgetAuditEventDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind of record.</summary>
    public string SubjectType { get; init; } = string.Empty;

    /// <summary>Gets the record.</summary>
    public Guid SubjectId { get; init; }

    /// <summary>Gets what was done.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>Gets the status before.</summary>
    public string? FromStatus { get; init; }

    /// <summary>Gets the status after.</summary>
    public string? ToStatus { get; init; }

    /// <summary>Gets who acted.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets why.</summary>
    public string? Comment { get; init; }

    /// <summary>Gets the details.</summary>
    public JsonElement? Payload { get; init; }

    /// <summary>Gets when.</summary>
    public DateTime? CreatedAt { get; init; }
}
