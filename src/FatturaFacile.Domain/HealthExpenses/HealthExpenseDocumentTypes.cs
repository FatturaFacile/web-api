// <copyright file="HealthExpenseDocumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HealthExpenses;

/// <summary>The documents that can be flagged as health expenses.</summary>
public static class HealthExpenseDocumentTypes
{
    /// <summary>A sales invoice.</summary>
    public const string Invoice = "invoice";

    /// <summary>A commercial document (receipt).</summary>
    public const string CommercialDocument = "commercial_document";

    /// <summary>Gets every document type.</summary>
    public static IReadOnlyList<string> All { get; } = [Invoice, CommercialDocument];
}
