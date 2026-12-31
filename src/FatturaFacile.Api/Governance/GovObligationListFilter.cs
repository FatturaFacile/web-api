// <copyright file="GovObligationListFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Governance;

/// <summary>The filters of the compliance calendar.</summary>
public sealed class GovObligationListFilter
{
    /// <summary>Gets or sets the "framework" filter: only of this framework.</summary>
    [FromQuery(Name = "framework")]
    public string? Framework { get; set; }

    /// <summary>Gets or sets the "jurisdiction" filter: only of this jurisdiction.</summary>
    [FromQuery(Name = "jurisdiction")]
    public string? Jurisdiction { get; set; }

    /// <summary>Gets or sets the "status" filter: only in this state.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the "owner_id" filter: only of this owner.</summary>
    [FromQuery(Name = "owner_id")]
    public string? OwnerId { get; set; }

    /// <summary>Gets or sets the "overdue" filter: only open obligations past their due date when true.</summary>
    [FromQuery(Name = "overdue")]
    public string? Overdue { get; set; }

    /// <summary>Gets or sets the "due_within_days" filter: only open obligations due in the next days.</summary>
    [FromQuery(Name = "due_within_days")]
    public string? DueWithinDays { get; set; }

    /// <summary>Gets or sets the "search" filter: part of the title.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; set; }
}
