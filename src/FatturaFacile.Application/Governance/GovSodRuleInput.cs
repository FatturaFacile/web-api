// <copyright file="GovSodRuleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Governance;

/// <summary>The fields of a segregation of duties rule, on creation or change.</summary>
public sealed class GovSodRuleInput
{
    /// <summary>Gets or sets the code; set on creation only.</summary>
    public string? Code { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description
    {
        get;
        set => (field, DescriptionSent) = (value, true);
    }

    /// <summary>Gets or sets the duties of group A.</summary>
    public IReadOnlyList<string>? DutiesA { get; set; }

    /// <summary>Gets or sets the duties of group B.</summary>
    public IReadOnlyList<string>? DutiesB { get; set; }

    /// <summary>Gets or sets the severity.</summary>
    public string? Severity { get; set; }

    /// <summary>Gets or sets a value indicating whether the rule is checked.</summary>
    public bool? IsActive { get; set; }

    /// <summary>Gets a value indicating whether the description was sent.</summary>
    [JsonIgnore]
    public bool DescriptionSent { get; private set; }
}
