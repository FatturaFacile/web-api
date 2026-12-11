// <copyright file="WarrantyClaimFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Returns;

/// <summary>
/// The query-string filters of the warranty claim list.
/// </summary>
public sealed class WarrantyClaimFilterQuery
{
    /// <summary>Gets or sets the status.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the warranty.</summary>
    [FromQuery(Name = "warranty_id")]
    public string? WarrantyId { get; set; }

    /// <summary>Gets or sets the return authorisation.</summary>
    [FromQuery(Name = "rma_id")]
    public string? RmaId { get; set; }
}
