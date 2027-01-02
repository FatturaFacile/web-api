// <copyright file="SurveyResponseFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.CustomerSatisfaction;

/// <summary>
/// Query string of the answer list.
/// </summary>
public sealed class SurveyResponseFilter
{
    /// <summary>Gets part of the comment.</summary>
    [FromQuery(Name = "q")]
    public string? Search { get; init; }

    /// <summary>Gets the instrument filter.</summary>
    [FromQuery(Name = "survey_type")]
    public string? SurveyType { get; init; }

    /// <summary>Gets the detractor filter: "true", "false", "1" or "0".</summary>
    [FromQuery(Name = "is_detractor")]
    public string? IsDetractor { get; init; }

    /// <summary>Gets the customer filter.</summary>
    [FromQuery(Name = "customer_id")]
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the department filter.</summary>
    [FromQuery(Name = "department_code")]
    public string? DepartmentCode { get; init; }

    /// <summary>Gets the technician filter.</summary>
    [FromQuery(Name = "technician_id")]
    public Guid? TechnicianId { get; init; }

    /// <summary>Gets the product line filter.</summary>
    [FromQuery(Name = "product_line_code")]
    public string? ProductLineCode { get; init; }

    /// <summary>Gets the branch filter.</summary>
    [FromQuery(Name = "branch_code")]
    public string? BranchCode { get; init; }

    /// <summary>Gets the first day.</summary>
    [FromQuery(Name = "from")]
    public DateOnly? From { get; init; }

    /// <summary>Gets the last day.</summary>
    [FromQuery(Name = "to")]
    public DateOnly? To { get; init; }

    /// <summary>Gets the page.</summary>
    [FromQuery(Name = "page")]
    public string? Page { get; init; }

    /// <summary>Gets the page size.</summary>
    [FromQuery(Name = "per_page")]
    public string? PerPage { get; init; }
}
