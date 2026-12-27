// <copyright file="GovSodExceptionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>A new exception to a segregation of duties rule.</summary>
public sealed class GovSodExceptionInput
{
    /// <summary>Gets or sets the rule.</summary>
    public Guid? RuleId { get; set; }

    /// <summary>Gets or sets the member it covers.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets why it is granted.</summary>
    public string? Justification { get; set; }

    /// <summary>Gets or sets the last day it is valid.</summary>
    public DateOnly? ExpiresAt { get; set; }
}
