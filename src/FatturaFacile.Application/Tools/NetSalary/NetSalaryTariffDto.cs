// <copyright file="NetSalaryTariffDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>A canton whose withholding tax tariff was imported.</summary>
/// <param name="Canton">The canton code.</param>
/// <param name="ValidFrom">The first day of validity of the newest file of the year.</param>
public sealed record NetSalaryTariffDto(string Canton, DateOnly ValidFrom);
