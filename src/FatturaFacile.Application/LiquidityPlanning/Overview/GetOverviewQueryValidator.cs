// <copyright file="GetOverviewQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>Validates <see cref="GetOverviewQuery"/>.</summary>
/// <param name="scenarios">The saved scenarios.</param>
public sealed class GetOverviewQueryValidator(IRepository<WhatIfScenario> scenarios) : OverviewQueryValidator<GetOverviewQuery>(scenarios);
