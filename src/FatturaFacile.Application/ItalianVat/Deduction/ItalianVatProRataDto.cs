// <copyright file="ItalianVatProRataDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Deduction;

/// <summary>
/// The recorded pro-rata of a year and the percentage in force.
/// </summary>
/// <param name="Rate">The recorded rate, if any.</param>
/// <param name="PercentageInForce">The percentage applied to the purchases of the year.</param>
public sealed record ItalianVatProRataDto(ItalianVatProRataRateDto? Rate, int PercentageInForce);
