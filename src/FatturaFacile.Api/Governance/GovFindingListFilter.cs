// <copyright file="GovFindingListFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Governance;

/// <summary>The filters of the finding list.</summary>
public sealed class GovFindingListFilter
{
    /// <summary>Gets or sets the status.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the severity.</summary>
    [FromQuery(Name = "severity")]
    public string? Severity { get; set; }

    /// <summary>Gets or sets the source.</summary>
    [FromQuery(Name = "source")]
    public string? Source { get; set; }

    /// <summary>Gets or sets the audit.</summary>
    [FromQuery(Name = "audit_id")]
    public string? AuditId { get; set; }

    /// <summary>Gets or sets the control.</summary>
    [FromQuery(Name = "control_id")]
    public string? ControlId { get; set; }

    /// <summary>Gets or sets the owner.</summary>
    [FromQuery(Name = "owner_id")]
    public string? OwnerId { get; set; }

    /// <summary>Gets or sets the open filter.</summary>
    [FromQuery(Name = "open")]
    public string? Open { get; set; }

    /// <summary>Gets or sets the overdue filter.</summary>
    [FromQuery(Name = "overdue")]
    public string? Overdue { get; set; }

    /// <summary>Gets or sets the searched text.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; set; }
}
