// <copyright file="ListTaxVatRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Lists the VAT codes with their rate history.</summary>
/// <param name="Country">The jurisdiction; "EU" or "EU-27" for every Member State.</param>
/// <param name="Category">The category.</param>
/// <param name="OnDate">Keeps the codes with a rate on this day ("yyyy-MM-dd").</param>
/// <param name="Search">A text of the code or name.</param>
public sealed record ListTaxVatRatesQuery(string? Country, string? Category, string? OnDate, string? Search) : IRequest<IReadOnlyList<TaxVatRateCodeDto>>;
