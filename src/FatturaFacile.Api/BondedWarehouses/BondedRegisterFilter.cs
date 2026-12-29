// <copyright file="BondedRegisterFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.BondedWarehouses;

/// <summary>
/// Query string of the guarantee ledger, IVA register and audit log lists and exports.
/// </summary>
public sealed class BondedRegisterFilter
{
    /// <summary>Gets the authorization filter.</summary>
    [FromQuery(Name = "authorization_id")]
    public Guid? AuthorizationId { get; init; }

    /// <summary>Gets the product filter.</summary>
    [FromQuery(Name = "product_id")]
    public Guid? ProductId { get; init; }

    /// <summary>Gets the movement type filter.</summary>
    [FromQuery(Name = "movement_type")]
    public string? MovementType { get; init; }

    /// <summary>Gets the direction filter.</summary>
    [FromQuery(Name = "direction")]
    public string? Direction { get; init; }

    /// <summary>Gets the audit type filter.</summary>
    [FromQuery(Name = "audit_type")]
    public string? AuditType { get; init; }

    /// <summary>Gets the discrepancy status filter.</summary>
    [FromQuery(Name = "discrepancy_status")]
    public string? DiscrepancyStatus { get; init; }

    /// <summary>Gets the first day filter.</summary>
    [FromQuery(Name = "date_from")]
    public DateOnly? DateFrom { get; init; }

    /// <summary>Gets the last day filter.</summary>
    [FromQuery(Name = "date_to")]
    public DateOnly? DateTo { get; init; }

    /// <summary>Gets the page filter.</summary>
    [FromQuery(Name = "page")]
    public string? Page { get; init; }

    /// <summary>Gets the page size filter.</summary>
    [FromQuery(Name = "per_page")]
    public string? PerPage { get; init; }
}
