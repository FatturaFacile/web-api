// <copyright file="PrintDocumentSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>A document to print, independent of its type.</summary>
public sealed record PrintDocumentSource
{
    /// <summary>Gets the customer.</summary>
    public Guid ContactId { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the language of the document.</summary>
    public string? Locale { get; init; }

    /// <summary>Gets the fields of the "document" variables.</summary>
    public IReadOnlyDictionary<string, object?> Document { get; init; } = new Dictionary<string, object?>(StringComparer.Ordinal);

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<IReadOnlyDictionary<string, object?>> Lines { get; init; } = [];

    /// <summary>Gets the totals; empty for a delivery note.</summary>
    public IReadOnlyDictionary<string, object?> Totals { get; init; } = new Dictionary<string, object?>(StringComparer.Ordinal);

    /// <summary>Gets the payment data.</summary>
    public IReadOnlyDictionary<string, object?> Payment { get; init; } = new Dictionary<string, object?>(StringComparer.Ordinal);

    /// <summary>Gets the invoice a QR-bill can be built for.</summary>
    public Invoice? Invoice { get; init; }
}
