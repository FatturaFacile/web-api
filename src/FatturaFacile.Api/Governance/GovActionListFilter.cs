// <copyright file="GovActionListFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Governance;

/// <summary>The filters of the action list.</summary>
public sealed class GovActionListFilter
{
    /// <summary>Gets or sets the status.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the finding.</summary>
    [FromQuery(Name = "finding_id")]
    public string? FindingId { get; set; }

    /// <summary>Gets or sets the owner.</summary>
    [FromQuery(Name = "owner_id")]
    public string? OwnerId { get; set; }

    /// <summary>Gets or sets the own actions filter.</summary>
    [FromQuery(Name = "mine")]
    public string? Mine { get; set; }

    /// <summary>Gets or sets the overdue filter.</summary>
    [FromQuery(Name = "overdue")]
    public string? Overdue { get; set; }
}
