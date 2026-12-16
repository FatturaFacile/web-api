// <copyright file="LeaseBucketsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaseAccounting.Reports;

/// <summary>Undiscounted payments by maturity.</summary>
/// <param name="WithinOneYear">Due within one year.</param>
/// <param name="OneToFiveYears">Due between one and five years.</param>
/// <param name="OverFiveYears">Due after five years.</param>
public sealed record LeaseBucketsDto(string WithinOneYear, string OneToFiveYears, string OverFiveYears);
