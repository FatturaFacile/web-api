// <copyright file="IntercompanyWorkflowEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// One transition of a consolidation run.
/// </summary>
public sealed record IntercompanyWorkflowEventDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the status before.</summary>
    public string FromStatus { get; init; } = string.Empty;

    /// <summary>Gets the status after.</summary>
    public string ToStatus { get; init; } = string.Empty;

    /// <summary>Gets the action: advance, lock, post or reopen.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>Gets the reason of a reopening.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets who made it.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets when it was made.</summary>
    public DateTime? CreatedAt { get; init; }
}
