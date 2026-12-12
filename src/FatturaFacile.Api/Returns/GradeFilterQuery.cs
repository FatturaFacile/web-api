// <copyright file="GradeFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Returns;

/// <summary>
/// The query-string filter of the grading inspection and refurbished item lists.
/// </summary>
public sealed class GradeFilterQuery
{
    /// <summary>Gets or sets the grade.</summary>
    [FromQuery(Name = "grade")]
    public string? Grade { get; set; }
}
