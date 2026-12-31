// <copyright file="GovAuditListFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Governance;

/// <summary>The filters of the audit list.</summary>
public sealed class GovAuditListFilter
{
    /// <summary>Gets or sets the status.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the plan.</summary>
    [FromQuery(Name = "audit_plan_id")]
    public string? AuditPlanId { get; set; }

    /// <summary>Gets or sets the kind.</summary>
    [FromQuery(Name = "audit_type")]
    public string? AuditType { get; set; }

    /// <summary>Gets or sets the late filter.</summary>
    [FromQuery(Name = "late")]
    public string? Late { get; set; }
}
