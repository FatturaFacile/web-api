// <copyright file="DmsRetentionPolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>A retention policy of the document manager.</summary>
public sealed record DmsRetentionPolicyDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the type of document the policy covers.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets how many months the documents are kept.</summary>
    public int RetentionMonths { get; init; }

    /// <summary>Gets what happens when the time is over.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the policy is in force.</summary>
    public bool IsActive { get; init; }
}
