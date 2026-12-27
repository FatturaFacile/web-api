// <copyright file="GovAuditPlanInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Governance;

/// <summary>An audit plan, on creation or change.</summary>
public sealed class GovAuditPlanInput
{
    /// <summary>Gets or sets the year.</summary>
    public int? Year
    {
        get;
        set => (field, YearSent) = (value, true);
    }

    /// <summary>Gets or sets the title.</summary>
    public string? Title
    {
        get;
        set => (field, TitleSent) = (value, true);
    }

    /// <summary>Gets or sets the description.</summary>
    public string? Description
    {
        get;
        set => (field, DescriptionSent) = (value, true);
    }

    /// <summary>Gets a value indicating whether the year was sent.</summary>
    [JsonIgnore]
    public bool YearSent { get; private set; }

    /// <summary>Gets a value indicating whether the title was sent.</summary>
    [JsonIgnore]
    public bool TitleSent { get; private set; }

    /// <summary>Gets a value indicating whether the description was sent.</summary>
    [JsonIgnore]
    public bool DescriptionSent { get; private set; }
}
