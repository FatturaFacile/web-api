// <copyright file="SurveyDimensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CustomerSatisfaction;

/// <summary>
/// The dimensions a rule assigns to its surveys when the event does not name them.
/// </summary>
public sealed class SurveyDimensions
{
    /// <summary>Gets or sets the department.</summary>
    public string? DepartmentCode { get; set; }

    /// <summary>Gets or sets the product line.</summary>
    public string? ProductLineCode { get; set; }

    /// <summary>Gets or sets the branch.</summary>
    public string? BranchCode { get; set; }
}
