// <copyright file="GetFiscalVatRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FiscalEngine.Queries;

/// <summary>
/// Gets the VAT rates of a country on a supply date.
/// </summary>
/// <param name="Country">The country code.</param>
/// <param name="On">The supply date.</param>
/// <param name="Amount">The amount (validated, not used by the rates).</param>
/// <param name="Code">The rule code (validated, not used by the rates).</param>
public sealed record GetFiscalVatRatesQuery(string Country, string? On, string? Amount, string? Code) : IQuery<FiscalVatRatesDto>, IFiscalEngineQuery;
