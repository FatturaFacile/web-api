// <copyright file="CustomFieldTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CustomFields;

/// <summary>The data types of a custom field.</summary>
public static class CustomFieldTypes
{
    /// <summary>Text.</summary>
    public const string Text = "text";

    /// <summary>Number.</summary>
    public const string Number = "number";

    /// <summary>Date.</summary>
    public const string Date = "date";

    /// <summary>Yes or no.</summary>
    public const string Boolean = "boolean";

    /// <summary>One of a list.</summary>
    public const string Select = "select";

    /// <summary>Several of a list.</summary>
    public const string Multiselect = "multiselect";

    /// <summary>Computed from other fields.</summary>
    public const string Formula = "formula";

    /// <summary>A link to a record.</summary>
    public const string EntityReference = "entity_reference";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [Text, Number, Date, Boolean, Select, Multiselect, Formula, EntityReference];

    /// <summary>Tells whether the value names a type.</summary>
    /// <param name="type">The value.</param>
    /// <returns><see langword="true"/> when it is a type.</returns>
    public static bool IsKnown(string? type) => type is not null && All.Contains(type, StringComparer.Ordinal);
}
