// <copyright file="ScenarioRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.LiquidityPlanning;
using FluentValidation.Results;

namespace FatturaFacile.Application.LiquidityPlanning.Scenarios;

/// <summary>The rules of a what-if scenario (Laravel "ScenarioRequest").</summary>
public static class ScenarioRules
{
    private const decimal MaxAmount = 999_999_999_999m;

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, ScenarioFields body)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "name", body.Name, Presence.Required, 120);
        ContractRules.Text(failures, "description", body.Description, Presence.Optional, 2000);
        if (body.Levers.Value is not { IsEmpty: false } levers)
        {
            ContractRules.Add(failures, "levers", "The levers field is required.");
            return;
        }

        CheckLevers(failures, levers);
    }

    /// <summary>Checks the ranges of the levers of a form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="levers">The levers.</param>
    public static void CheckLevers(ICollection<ValidationFailure> failures, LeversInput levers)
    {
        ArgumentNullException.ThrowIfNull(levers);
        ClmValidation.Whole(failures, "levers.collection_delay_days", levers.CollectionDelayDays, Presence.Optional, 0, 180);
        ClmValidation.Whole(failures, "levers.collection_delay_share_percent", levers.CollectionDelaySharePercent, Presence.Optional, 0, 100);
        ContractRules.Amount(failures, "levers.inflow_change_percent", levers.InflowChangePercent, Presence.Optional, -100m, 100m);
        ContractRules.Amount(failures, "levers.outflow_change_percent", levers.OutflowChangePercent, Presence.Optional, -100m, 300m);
        ContractRules.Amount(failures, "levers.raw_material_increase_percent", levers.RawMaterialIncreasePercent, Presence.Optional, 0m, 300m);
        ClmValidation.Whole(failures, "levers.capex_acceleration_days", levers.CapexAccelerationDays, Presence.Optional, 0, 365);
        ContractRules.Amount(failures, "levers.capex_change_percent", levers.CapexChangePercent, Presence.Optional, -100m, 300m);
        ContractRules.Amount(failures, "levers.additional_financing_amount", levers.AdditionalFinancingAmount, Presence.Optional, 0m, MaxAmount);
    }

    /// <summary>Copies the fields to a scenario.</summary>
    /// <param name="scenario">The scenario.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(WhatIfScenario scenario, ScenarioFields body)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        ArgumentNullException.ThrowIfNull(body);
        scenario.Name = body.Name.Value!;
        scenario.Description = body.Description.Value;
        scenario.LeversJson = Levers.From(body.Levers.Value).ToJson();
    }
}
