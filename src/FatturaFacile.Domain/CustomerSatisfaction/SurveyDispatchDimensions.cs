// <copyright file="SurveyDispatchDimensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CustomerSatisfaction;

/// <summary>
/// The dimensions of one invitation, copied later onto its answer.
/// </summary>
public sealed class SurveyDispatchDimensions
{
    /// <summary>Gets or sets the department.</summary>
    public string? DepartmentCode { get; set; }

    /// <summary>Gets or sets the technician.</summary>
    public Guid? TechnicianId { get; set; }

    /// <summary>Gets or sets the product line.</summary>
    public string? ProductLineCode { get; set; }

    /// <summary>Gets or sets the branch.</summary>
    public string? BranchCode { get; set; }
}
