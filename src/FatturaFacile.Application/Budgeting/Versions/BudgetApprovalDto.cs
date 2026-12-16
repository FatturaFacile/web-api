// <copyright file="BudgetApprovalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>A step of the approval of a version.</summary>
public sealed record BudgetApprovalDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the version.</summary>
    public Guid VersionId { get; init; }

    /// <summary>Gets the action.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>Gets the status before.</summary>
    public string FromStatus { get; init; } = string.Empty;

    /// <summary>Gets the status after.</summary>
    public string ToStatus { get; init; } = string.Empty;

    /// <summary>Gets who acted.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets why.</summary>
    public string? Comment { get; init; }

    /// <summary>Gets when.</summary>
    public DateTime? CreatedAt { get; init; }
}
