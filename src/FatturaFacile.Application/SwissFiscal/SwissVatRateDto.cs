// <copyright file="SwissVatRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// A Swiss VAT rate.
/// </summary>
/// <param name="Code">The code of the rate.</param>
/// <param name="Percent">The percentage as a decimal string.</param>
public sealed record SwissVatRateDto(string Code, string Percent);
