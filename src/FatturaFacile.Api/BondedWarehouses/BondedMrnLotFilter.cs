// <copyright file="BondedMrnLotFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.BondedWarehouses;

/// <summary>
/// Query string of the bonded lot list.
/// </summary>
public sealed class BondedMrnLotFilter
{
    /// <summary>Gets the filter: part of the MRN.</summary>
    [FromQuery(Name = "mrn")]
    public string? Mrn { get; init; }

    /// <summary>Gets the filter: start of the TARIC code.</summary>
    [FromQuery(Name = "taric")]
    public string? Taric { get; init; }

    /// <summary>Gets the filter: country of origin.</summary>
    [FromQuery(Name = "origin")]
    public string? Origin { get; init; }

    /// <summary>Gets the filter: customs status.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; init; }

    /// <summary>Gets the filter: authorization.</summary>
    [FromQuery(Name = "authorization_id")]
    public Guid? AuthorizationId { get; init; }

    /// <summary>Gets the filter: product.</summary>
    [FromQuery(Name = "product_id")]
    public Guid? ProductId { get; init; }

    /// <summary>Gets the filter: declaration type.</summary>
    [FromQuery(Name = "declaration_type")]
    public string? DeclarationType { get; init; }

    /// <summary>Gets the filter: regime.</summary>
    [FromQuery(Name = "regime_type")]
    public string? RegimeType { get; init; }

    /// <summary>Gets the filter: only lots with a balance.</summary>
    [FromQuery(Name = "has_balance")]
    public string? HasBalance { get; init; }

    /// <summary>Gets the filter: the page, from 1.</summary>
    [FromQuery(Name = "page")]
    public string? Page { get; init; }

    /// <summary>Gets the filter: the page size, at most 100.</summary>
    [FromQuery(Name = "per_page")]
    public string? PerPage { get; init; }
}
