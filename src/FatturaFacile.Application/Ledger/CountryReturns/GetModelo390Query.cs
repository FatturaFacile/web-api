// <copyright file="GetModelo390Query.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Reads the Spanish annual VAT summary (Laravel "CountryVatReturnController@modelo390"). Needs accounting access (Laravel policy
/// "viewReturns").
/// </summary>
/// <param name="Year">The calendar year (2000 to 2100).</param>
public sealed record GetModelo390Query(int? Year) : IQuery<CountryVatReturnDto>;
