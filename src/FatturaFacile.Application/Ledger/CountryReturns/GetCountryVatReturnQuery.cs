// <copyright file="GetCountryVatReturnQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Reads a national VAT return (Laravel "CountryVatReturnController@ustva", "@modelo303" and "@ca3"). Needs accounting access
/// (Laravel policy "viewReturns").
/// </summary>
/// <param name="Form">The form: "ustva", "modelo-303" or "ca3".</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Credit">The credit that is set against the VAT due.</param>
public sealed record GetCountryVatReturnQuery(string Form, DateOnly? From, DateOnly? To, decimal? Credit) : IQuery<CountryVatReturnDto>, ICountryVatReturnRequest;
