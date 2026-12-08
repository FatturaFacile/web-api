// <copyright file="FiscalWithholdingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalEngine.Queries;

/// <summary>
/// The withholding answer of an engine; amounts and rate with two decimals.
/// </summary>
/// <param name="Code">The rule code.</param>
/// <param name="Rate">The rate.</param>
/// <param name="Gross">The gross amount.</param>
/// <param name="Withheld">The tax withheld.</param>
/// <param name="Net">The net amount.</param>
/// <param name="Country">The country code.</param>
/// <param name="On">The supply date.</param>
public sealed record FiscalWithholdingDto(string Code, string Rate, string Gross, string Withheld, string Net, string Country, DateOnly On);
