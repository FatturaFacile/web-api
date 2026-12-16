// <copyright file="ExportForecastXlsxQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>Validates <see cref="ExportForecastXlsxQuery"/>.</summary>
/// <param name="scenarios">The saved scenarios.</param>
public sealed class ExportForecastXlsxQueryValidator(IRepository<WhatIfScenario> scenarios) : OverviewQueryValidator<ExportForecastXlsxQuery>(scenarios);
