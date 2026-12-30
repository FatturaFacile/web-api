// <copyright file="GovControlListFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Governance;

/// <summary>The filters of the list of controls.</summary>
public sealed class GovControlListFilter
{
    /// <summary>Gets or sets the "status" filter: only in this state.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the "control_type" filter: only of this type.</summary>
    [FromQuery(Name = "control_type")]
    public string? ControlType { get; set; }

    /// <summary>Gets or sets the "frequency" filter: only with this frequency.</summary>
    [FromQuery(Name = "frequency")]
    public string? Frequency { get; set; }

    /// <summary>Gets or sets the "owner_id" filter: only of this owner.</summary>
    [FromQuery(Name = "owner_id")]
    public string? OwnerId { get; set; }

    /// <summary>Gets or sets the "risk_id" filter: only mitigating this risk.</summary>
    [FromQuery(Name = "risk_id")]
    public string? RiskId { get; set; }

    /// <summary>Gets or sets the "test_overdue" filter: only active controls with a late test when true.</summary>
    [FromQuery(Name = "test_overdue")]
    public string? TestOverdue { get; set; }

    /// <summary>Gets or sets the "search" filter: part of the code or title.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; set; }
}
