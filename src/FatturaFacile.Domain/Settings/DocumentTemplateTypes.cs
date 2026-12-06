// <copyright file="DocumentTemplateTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Settings;

/// <summary>
/// The document types a <see cref="DocumentTemplate"/> can brand. "default" applies to every type and a row per type
/// overrides it field by field.
/// </summary>
public static class DocumentTemplateTypes
{
    /// <summary>
    /// The template applied to every document type.
    /// </summary>
    public const string Default = "default";

    /// <summary>
    /// Gets the supported types, in the order Laravel declares them.
    /// </summary>
    public static IReadOnlyList<string> All { get; } =
        [Default, "invoice", "credit_note", "proforma", "quote", "order", "delivery_note", "work_order", "service_report"];

    /// <summary>
    /// Determines whether a type is supported (case-sensitive, like Laravel "Rule::in").
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> when the type is one of <see cref="All"/>.</returns>
    public static bool IsValid(string? type) => type is not null && All.Contains(type, StringComparer.Ordinal);
}
