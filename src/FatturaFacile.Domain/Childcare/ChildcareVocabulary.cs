// <copyright file="ChildcareVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Childcare;

/// <summary>The closed lists of the childcare module.</summary>
public static class ChildcareVocabulary
{
    /// <summary>Gets the relationships of a reference person.</summary>
    public static IReadOnlyList<string> Relationships { get; } = ["mother", "father", "guardian", "grandparent", "relative", "other"];

    /// <summary>Gets the weekdays of a weekly plan.</summary>
    public static IReadOnlyList<string> Weekdays { get; } = ["mon", "tue", "wed", "thu", "fri", "sat", "sun"];

    /// <summary>Gets the meals of a weekly plan.</summary>
    public static IReadOnlyList<string> Meals { get; } = ["breakfast", "lunch", "snack", "dinner"];

    /// <summary>Gets the bases of a fee plan.</summary>
    public static IReadOnlyList<string> FeeBases { get; } = ["monthly_flat", "per_day"];

    /// <summary>Gets the categories of a note.</summary>
    public static IReadOnlyList<string> NoteCategories { get; } = ["general", "meal", "sleep", "activity", "health", "behaviour"];

    /// <summary>Gets the reasons of an absence.</summary>
    public static IReadOnlyList<string> AbsenceReasons { get; } = ["sick", "holiday", "other"];
}
