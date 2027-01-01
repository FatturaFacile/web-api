// <copyright file="CrmScoreItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>One contribution to the score of a lead.</summary>
public sealed class CrmScoreItem
{
    /// <summary>Gets or sets the rule.</summary>
    public Guid? RuleId { get; set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the name again, as the rule list of the screen reads it.</summary>
    public string Rule { get; set; } = string.Empty;

    /// <summary>Gets or sets the points.</summary>
    public int Points { get; set; }

    /// <summary>Gets or sets why the rule applied.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets how many times the rule applied.</summary>
    public int Applications { get; set; } = 1;
}
