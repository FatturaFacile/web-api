// <copyright file="DisposalProposalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The proposal to dispose of a preservation package.</summary>
public sealed record DisposalProposalDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the package.</summary>
    public Guid PackageId { get; init; }

    /// <summary>Gets the name of the package.</summary>
    public string? PackageName { get; init; }

    /// <summary>Gets the state: pending, approved, rejected or executed.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the day the retention of the package ended.</summary>
    public DateOnly ExpiryDate { get; init; }

    /// <summary>Gets the note of who proposed the disposal.</summary>
    public string? Note { get; init; }

    /// <summary>Gets who proposed the disposal.</summary>
    public Guid ProposedBy { get; init; }

    /// <summary>Gets when the disposal was proposed.</summary>
    public DateTime ProposedAt { get; init; }

    /// <summary>Gets who decided.</summary>
    public Guid? DecidedBy { get; init; }

    /// <summary>Gets when the disposal was decided.</summary>
    public DateTime? DecidedAt { get; init; }

    /// <summary>Gets the note of who decided.</summary>
    public string? DecisionNote { get; init; }

    /// <summary>Gets who executed the disposal.</summary>
    public Guid? ExecutedBy { get; init; }

    /// <summary>Gets when the disposal was executed.</summary>
    public DateTime? ExecutedAt { get; init; }
}
