// <copyright file="SupplierReturnFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Returns;

/// <summary>
/// The query-string filters of the supplier return list.
/// </summary>
public sealed class SupplierReturnFilterQuery
{
    /// <summary>Gets or sets the status.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the supplier.</summary>
    [FromQuery(Name = "supplier_id")]
    public string? SupplierId { get; set; }

    /// <summary>Gets or sets the part of the return number.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; set; }
}
