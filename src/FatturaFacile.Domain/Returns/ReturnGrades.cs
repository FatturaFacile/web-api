// <copyright file="ReturnGrades.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// The grades the returns bench gives a returned unit (Laravel "ReturnGradingInspection::Grades").
/// </summary>
public static class ReturnGrades
{
    /// <summary>As new: goes back to the primary stock.</summary>
    public const string GradeA = "grade_a";

    /// <summary>Good with signs of use: becomes a B-stock item devalued by the setting of the company.</summary>
    public const string GradeB = "grade_b";

    /// <summary>Poor: becomes a B-stock item devalued further.</summary>
    public const string GradeC = "grade_c";

    /// <summary>Not sellable: scrapped or sent back to the supplier.</summary>
    public const string ScrapOrSupplier = "scrap_or_supplier";

    /// <summary>Gets every grade.</summary>
    public static IReadOnlyList<string> All { get; } = [GradeA, GradeB, GradeC, ScrapOrSupplier];
}
