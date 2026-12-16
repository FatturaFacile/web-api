// <copyright file="ExportReportPdfQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>Validates <see cref="ExportReportPdfQuery"/>.</summary>
/// <param name="scenarios">The saved scenarios.</param>
public sealed class ExportReportPdfQueryValidator(IRepository<WhatIfScenario> scenarios) : OverviewQueryValidator<ExportReportPdfQuery>(scenarios);
