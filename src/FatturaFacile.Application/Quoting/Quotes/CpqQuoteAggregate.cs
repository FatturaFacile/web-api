// <copyright file="CpqQuoteAggregate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quoting;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// A quote revision with its sections and lines.
/// </summary>
/// <param name="Quote">The revision.</param>
/// <param name="Sections">The sections.</param>
/// <param name="Lines">The lines.</param>
public sealed record CpqQuoteAggregate(CpqQuote Quote, IReadOnlyList<CpqQuoteSection> Sections, IReadOnlyList<CpqQuoteLine> Lines);
