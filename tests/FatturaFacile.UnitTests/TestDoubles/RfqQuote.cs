// <copyright file="RfqQuote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The quote of a supplier for one RFQ line; a <see langword="null"/> price is a no-bid.
/// </summary>
/// <param name="Line">The RFQ line.</param>
/// <param name="UnitPrice">The unit price, or <see langword="null"/> for a no-bid.</param>
/// <param name="LeadTimeDays">The lead time.</param>
public sealed record RfqQuote(RfqLine Line, decimal? UnitPrice, int? LeadTimeDays = null);
