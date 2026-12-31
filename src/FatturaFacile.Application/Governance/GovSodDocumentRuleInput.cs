// <copyright file="GovSodDocumentRuleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The configuration of a per-document segregation rule.</summary>
public sealed class GovSodDocumentRuleInput
{
    /// <summary>Gets or sets the severity.</summary>
    public string? Severity { get; set; }

    /// <summary>Gets or sets a value indicating whether the rule is checked.</summary>
    public bool? IsActive { get; set; }
}
