// <copyright file="ListQuoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>The simulation of a list.</summary>
/// <param name="ListType">The list type.</param>
/// <param name="PresentationDate">The presentation date.</param>
/// <param name="ValueDate">The value date of a cheque deposit.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Terms">The bank terms.</param>
/// <param name="Totals">The totals.</param>
/// <param name="Items">The effects.</param>
/// <param name="Castelletto">The castelletto of the bank.</param>
public sealed record ListQuoteDto(
    string ListType,
    DateOnly PresentationDate,
    DateOnly? ValueDate,
    string Currency,
    ListTerms Terms,
    ListTotals Totals,
    IReadOnlyList<ListQuoteRowDto> Items,
    CastellettoQuoteDto Castelletto);
