// <copyright file="CollectionErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Treasury.Collections;

/// <summary>The refusals of the collections.</summary>
public static class CollectionErrors
{
    /// <summary>The code of an unknown collection.</summary>
    public const string NotFoundCode = "treasury_collection_not_found";

    /// <summary>The code of a receipt above the expected amount.</summary>
    public const string ExceedsCode = "treasury_collection_exceeds_expected";

    /// <summary>The code of a receipt above what the invoice still owes.</summary>
    public const string InvoiceRefusedCode = "treasury_collection_invoice_refused";

    /// <summary>Builds the refusal of an unknown collection.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException NotFound() => new(NotFoundCode, "The collection does not exist.", parameters: null);

    /// <summary>Builds the refusal of an over-collection.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Exceeds() => new(ExceedsCode, "amount", "The collected amount exceeds the expected amount of the collection.");

    /// <summary>Builds the refusal of a receipt the invoice cannot take.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException InvoiceRefused() => new(InvoiceRefusedCode, "amount", "The invoice of the collection cannot take this payment.");
}
