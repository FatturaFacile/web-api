// <copyright file="CustomerReturnFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Returns;

/// <summary>
/// The query-string filters of the customer return list.
/// </summary>
public sealed class CustomerReturnFilterQuery
{
    /// <summary>Gets or sets the status.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the channel.</summary>
    [FromQuery(Name = "channel")]
    public string? Channel { get; set; }

    /// <summary>Gets or sets the part of the return number.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; set; }
}
