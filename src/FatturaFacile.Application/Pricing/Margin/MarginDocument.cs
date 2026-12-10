// <copyright file="MarginDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Pricing.Margin;

/// <summary>
/// A stored sales document as the margin guardrail sees it.
/// </summary>
/// <param name="Id">The document.</param>
/// <param name="PriceListId">The price list of the document.</param>
/// <param name="Lines">The lines.</param>
public sealed record MarginDocument(Guid Id, Guid? PriceListId, IReadOnlyList<MarginDocumentLine> Lines);
