// <copyright file="AdvanceReplacementFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Returns;

/// <summary>
/// The query-string filters of the advance replacement list.
/// </summary>
public sealed class AdvanceReplacementFilterQuery
{
    /// <summary>Gets or sets the status.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }
}
