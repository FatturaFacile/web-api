// <copyright file="BStockConditionGrades.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// The accepted codes of the Laravel enum behind "BStockConditionGrades".
/// </summary>
public static class BStockConditionGrades
{
    /// <summary>
    /// The code "grade_a_like_new".
    /// </summary>
    public const string GradeALikeNew = "grade_a_like_new";

    /// <summary>
    /// The code "grade_b_refurbished".
    /// </summary>
    public const string GradeBRefurbished = "grade_b_refurbished";

    /// <summary>
    /// The code "grade_c_salvage".
    /// </summary>
    public const string GradeCSalvage = "grade_c_salvage";

    /// <summary>
    /// The code "scrap_writeoff".
    /// </summary>
    public const string ScrapWriteoff = "scrap_writeoff";

    /// <summary>
    /// Gets every accepted code.
    /// </summary>
    public static IReadOnlyList<string> Values { get; } = [GradeALikeNew, GradeBRefurbished, GradeCSalvage, ScrapWriteoff];
}
