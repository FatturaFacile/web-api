// <copyright file="PreviewQuotePdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Renders the PDF of a quote in a chosen language for the live preview of the editor.
/// </summary>
/// <param name="QuoteId">The quote.</param>
/// <param name="Locale">The language: it, de, fr or en.</param>
/// <param name="ShowTechnicalDetails">Whether the PDF lists the unit breakdown (true) or only the package price (false).</param>
public sealed record PreviewQuotePdfQuery(Guid QuoteId, string? Locale, bool ShowTechnicalDetails = true) : IQuery<QuotePdfFile>;
