// <copyright file="ApplyReorderRulesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Writes the recommended thresholds of forecasts to the replenishment rules and the planning items, all or nothing.</summary>
/// <param name="ForecastIds">The forecasts.</param>
/// <param name="ProductIds">Products whose latest forecasts of every warehouse are applied.</param>
public sealed record ApplyReorderRulesCommand(IReadOnlyList<Guid?>? ForecastIds, IReadOnlyList<Guid?>? ProductIds)
    : ICommand<IReadOnlyList<AppliedReorderRuleDto>>, ITransactionalRequest;
