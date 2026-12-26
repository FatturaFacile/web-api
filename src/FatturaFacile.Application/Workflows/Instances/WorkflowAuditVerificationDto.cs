// <copyright file="WorkflowAuditVerificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The result of recomputing the audit chain.</summary>
public sealed record WorkflowAuditVerificationDto
{
    /// <summary>Gets a value indicating whether the chain is intact.</summary>
    public bool IsValid { get; init; }

    /// <summary>Gets the number of entries.</summary>
    public int ChainLength { get; init; }

    /// <summary>Gets the entries that match.</summary>
    public int VerifiedEntries { get; init; }

    /// <summary>Gets the newest hash.</summary>
    public string? LastHash { get; init; }

    /// <summary>Gets what does not match.</summary>
    public IReadOnlyList<string> Errors { get; init; } = [];
}
