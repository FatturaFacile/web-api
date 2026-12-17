// <copyright file="ControlPlanRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>The shape rules of a control plan.</summary>
public static class ControlPlanRules
{
    /// <summary>The most parameters of a plan.</summary>
    public const int MaxParameters = 200;

    private const decimal MaxValue = 9_999_999_999m;

    /// <summary>Validates the sent fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the plan is new.</param>
    public static void Check(ICollection<ValidationFailure> failures, ControlPlanFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        if (creating)
        {
            ContractRules.Text(failures, "code", body.Code, Presence.Required, 40);
        }
        else if (body.Code.HasValue)
        {
            ContractRules.Add(failures, "code", "The code field is prohibited.");
        }

        ContractRules.Text(failures, "name", body.Name, required, 190);
        ContractRules.OneOf(failures, "trigger_stage", body.TriggerStage, required, QualityInspectionVocabulary.TriggerStages);
        ContractRules.OneOf(failures, "sampling_method", body.SamplingMethod, required, QualityInspectionVocabulary.SamplingMethods);
        ContractRules.OneOf(failures, "inspection_level", body.InspectionLevel, Presence.Optional, QualityInspectionVocabulary.InspectionLevels);
        ContractRules.Text(failures, "instructions", body.Instructions, Presence.Optional, 4000);
        if (body.SamplingEveryN.Value is { } every && every is < 1 or > 100_000)
        {
            ContractRules.Add(failures, "sampling_every_n", "The sampling every n field must be between 1 and 100000.");
        }

        if (body.Aql.Value is { } aql && !AqlSamplingPlan.Series.Contains(aql))
        {
            ContractRules.Add(failures, "aql", "The selected aql is invalid.");
        }

        CheckParameters(failures, body.Parameters.Value);
    }

    private static void CheckParameters(ICollection<ValidationFailure> failures, IReadOnlyList<ControlPlanParameterLine>? lines)
    {
        if (lines is null)
        {
            return;
        }

        if (lines.Count > MaxParameters)
        {
            ContractRules.Add(failures, "parameters", "The parameters field must not have more than 200 items.");
            return;
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var key = "parameters." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var line = lines[index];
            ContractRules.Text(failures, key + "name", line.Name, Presence.Required, 190);
            ContractRules.OneOf(failures, key + "check_type", line.CheckType, Presence.Required, QualityInspectionVocabulary.CheckTypes);
            ContractRules.Text(failures, key + "unit", line.Unit, Presence.Optional, 20);
            ContractRules.Text(failures, key + "instrument_type", line.InstrumentType, Presence.Optional, 80);
            ContractRules.Amount(failures, key + "nominal_value", line.NominalValue, Presence.Optional, -MaxValue, MaxValue);
            ContractRules.Amount(failures, key + "lower_limit", line.LowerLimit, Presence.Optional, -MaxValue, MaxValue);
            ContractRules.Amount(failures, key + "upper_limit", line.UpperLimit, Presence.Optional, -MaxValue, MaxValue);
            if (line.Sequence.Value is < 1)
            {
                ContractRules.Add(failures, key + "sequence", "The sequence field must be at least 1.");
            }
        }
    }
}
