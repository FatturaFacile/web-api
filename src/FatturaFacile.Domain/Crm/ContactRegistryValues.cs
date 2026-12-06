// <copyright file="ContactRegistryValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>
/// The closed value lists of the company registry attributes of a contact.
/// </summary>
public static class ContactRegistryValues
{
    /// <summary>
    /// Gets the supported registry sources.
    /// </summary>
    public static IReadOnlyList<string> Sources { get; } = ["SwissZefixUidBfs", "ItalianBusinessRegisterCciaa", "EuViesVat"];

    /// <summary>
    /// Gets the supported legal forms.
    /// </summary>
    public static IReadOnlyList<string> LegalForms { get; } = ["SA_AG", "Sagl_GmbH", "SRL", "SPA", "DittaIndividuale", "Other"];

    /// <summary>
    /// Gets the supported VAT activity statuses.
    /// </summary>
    public static IReadOnlyList<string> VatActiveStatuses { get; } = ["Active", "Inactive", "Liquidation", "Ceased", "Unknown"];

    /// <summary>
    /// Gets the supported document languages.
    /// </summary>
    public static IReadOnlyList<string> DocumentLanguages { get; } = ["it", "en", "de", "fr"];

    /// <summary>
    /// Determines whether a value belongs to a list (case-sensitive).
    /// </summary>
    /// <param name="values">The list.</param>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is in the list.</returns>
    public static bool Contains(IReadOnlyList<string> values, string? value)
    {
        ArgumentNullException.ThrowIfNull(values);
        return value is not null && values.Contains(value, StringComparer.Ordinal);
    }
}
