// <copyright file="OverviewQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.LiquidityPlanning.Scenarios;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>Validates the parameters of the overview, the report and the exports (Laravel "OverviewRequest").</summary>
/// <typeparam name="TQuery">The query.</typeparam>
public abstract class OverviewQueryValidator<TQuery> : AbstractValidator<TQuery>
    where TQuery : OverviewFields
{
    private static readonly string[] Locales = ["it", "de", "fr", "en"];

    /// <summary>Initializes a new instance of the <see cref="OverviewQueryValidator{TQuery}"/> class.</summary>
    /// <param name="scenarios">The saved scenarios.</param>
    protected OverviewQueryValidator(IRepository<WhatIfScenario> scenarios)
    {
        ArgumentNullException.ThrowIfNull(scenarios);
        this.Check((query, failures) =>
        {
            ContractRules.OneOf(failures, "locale", query.Locale, Presence.Optional, Locales);
            if (query.Levers.Value is { } levers)
            {
                ScenarioRules.CheckLevers(failures, levers);
            }
        });
        this.CheckLookups(async (query, failures, cancellationToken) =>
        {
            if (query.ScenarioId.Value is { } id && await scenarios.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is null)
            {
                ContractRules.Add(failures, "scenario_id", "The selected scenario id is invalid.");
            }
        });
    }
}
