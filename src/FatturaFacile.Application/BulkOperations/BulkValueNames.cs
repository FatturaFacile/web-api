// <copyright file="BulkValueNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The wire names of types and options.</summary>
public static class BulkValueNames
{
    /// <summary>Keeps the existing record.</summary>
    public const string Skip = "skip";

    /// <summary>Updates the existing record.</summary>
    public const string UpdateExisting = "update_existing";

    /// <summary>Creates a second record.</summary>
    public const string CreateDuplicate = "create_duplicate";

    /// <summary>Parks the row for a decision.</summary>
    public const string FlagForReview = "flag_for_review";

    /// <summary>Writes only the filled cells.</summary>
    public const string MergeNonEmpty = "merge_non_empty";

    /// <summary>Writes every mapped cell.</summary>
    public const string Overwrite = "overwrite";

    /// <summary>Gets the duplicate strategies.</summary>
    public static IReadOnlyList<string> DedupeStrategies { get; } = [Skip, UpdateExisting, CreateDuplicate, FlagForReview];

    /// <summary>Gets the update modes.</summary>
    public static IReadOnlyList<string> UpdateModes { get; } = [MergeNonEmpty, Overwrite];

    /// <summary>Gets the change modes of bulk updates.</summary>
    public static IReadOnlyList<string> BulkUpdateModes { get; } = ["set", "clear", "increase_percent", "decrease_percent", "increase_amount", "decrease_amount"];

    /// <summary>Gets the name of a field type.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The name.</returns>
    [SuppressMessage("Style", "IDE0072:Populate switch", Justification = "Text is the default.")]
    public static string Of(BulkFieldType type) => type switch
    {
        BulkFieldType.WholeNumber => "integer",
        BulkFieldType.Number => "decimal",
        BulkFieldType.Flag => "boolean",
        BulkFieldType.Date => "date",
        BulkFieldType.Choice => "enum",
        BulkFieldType.Email => "email",
        BulkFieldType.Iban => "iban",
        BulkFieldType.Vat => "vat",
        BulkFieldType.FiscalCode => "fiscal_code",
        BulkFieldType.Phone => "phone",
        BulkFieldType.PostalCode => "postal_code",
        BulkFieldType.Lookup => "lookup",
        _ => "string",
    };
}
