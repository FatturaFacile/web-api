// <copyright file="SurveyEventFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CustomerSatisfaction;

/// <summary>
/// The dimensions of an ERP event, used to filter the rules and to break the results down.
/// </summary>
public sealed class SurveyEventFacts
{
    /// <summary>Gets or sets the department.</summary>
    public string? DepartmentCode { get; set; }

    /// <summary>Gets or sets the technician.</summary>
    public Guid? TechnicianId { get; set; }

    /// <summary>Gets or sets the product line.</summary>
    public string? ProductLineCode { get; set; }

    /// <summary>Gets or sets the branch.</summary>
    public string? BranchCode { get; set; }

    /// <summary>Gets or sets the customer tier.</summary>
    public string? CustomerTier { get; set; }

    /// <summary>Gets or sets the amount of the source record.</summary>
    public decimal? Amount { get; set; }
}
