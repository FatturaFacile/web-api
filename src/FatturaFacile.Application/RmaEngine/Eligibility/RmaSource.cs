// <copyright file="RmaSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Eligibility;

/// <summary>
/// The original sale a return refers to (Laravel "ReturnSource"), an invoice or a sales order, normalised for the eligibility rules.
/// </summary>
/// <param name="Type">The kind of source (see the source types of the RMA engine).</param>
/// <param name="Id">The invoice or the sales order.</param>
/// <param name="Number">The document number.</param>
/// <param name="Date">The date of the sale.</param>
/// <param name="CustomerId">The customer of the sale.</param>
/// <param name="Country">The fiscal regime of the sale.</param>
/// <param name="Currency">The currency of the sale.</param>
/// <param name="Lines">The lines with a product, by identifier.</param>
public sealed record RmaSource(
    string Type,
    Guid Id,
    string Number,
    DateOnly Date,
    Guid CustomerId,
    string Country,
    string Currency,
    IReadOnlyDictionary<Guid, RmaSourceLine> Lines);
