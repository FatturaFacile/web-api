// <copyright file="CountryVatReturnBoxDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// A box of a national VAT return form.
/// </summary>
/// <param name="Code">The box number of the form (Kennzahl, casilla or line).</param>
/// <param name="Description">What the box holds.</param>
/// <param name="Rate">The VAT rate of the box in percent, if it has one.</param>
/// <param name="Base">The taxable base, for the forms that show the base next to the tax in one box.</param>
/// <param name="Amount">The amount of the box.</param>
public sealed record CountryVatReturnBoxDto(string Code, string Description, decimal? Rate, decimal? Base, decimal Amount);
