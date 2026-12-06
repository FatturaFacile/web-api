// <copyright file="OrderReferenceHaystack.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The searchable text of an invoice.
/// </summary>
/// <param name="Text">The text, upper-case and without separators.</param>
/// <param name="Source">Where it comes from ("xml", "ebill" or "ocr").</param>
public sealed record OrderReferenceHaystack(string Text, string Source);
