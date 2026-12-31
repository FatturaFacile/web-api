// <copyright file="ListNetSalaryTariffsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>Lists the cantons whose withholding tax tariff of a year was imported.</summary>
/// <param name="Year">The calendar year.</param>
public sealed record ListNetSalaryTariffsQuery(int Year) : IRequest<IReadOnlyList<NetSalaryTariffDto>>;
