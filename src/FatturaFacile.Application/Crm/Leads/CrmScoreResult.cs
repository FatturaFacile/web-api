// <copyright file="CrmScoreResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>A computed score.</summary>
public sealed class CrmScoreResult
{
    /// <summary>Gets or sets the score between 0 and 100.</summary>
    public int Score { get; set; }

    /// <summary>Gets or sets the rating.</summary>
    public string Rating { get; set; } = string.Empty;

    /// <summary>Gets or sets the model: "default" or "tenant_rules".</summary>
    public string Model { get; set; } = "default";

    /// <summary>Gets or sets the contributions.</summary>
    public IReadOnlyList<CrmScoreItem> Breakdown { get; set; } = [];
}
