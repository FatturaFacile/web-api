// <copyright file="ChainPlanRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DownPayments;
using FluentValidation.Results;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The field rules of the source and the plan of a chain, worded like the Laravel form requests ("PlanRules").
/// </summary>
public static class ChainPlanRules
{
    private const decimal Hundred = 100m;

    private const int MaxLabel = 200;

    /// <summary>Checks the source and the plan.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="plan">The plan as sent.</param>
    public static void Check(ICollection<ValidationFailure> failures, ChainPlanSpec plan)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(plan);
        ContractRules.OneOf(failures, "source_type", plan.SourceType, Presence.Required, SourceTypes.All);
        _ = ContractRules.Filled(failures, "source_id", plan.SourceId, Presence.Required);
        ContractRules.OneOf(failures, "template", plan.Template, Presence.Optional, InstallmentPlanner.TemplateNames);
        var contract = string.Equals(plan.SourceType.Value, SourceTypes.Contract, StringComparison.Ordinal);
        CheckInstallments(failures, plan.Installments);
        CheckContract(failures, plan.Contract, contract);
    }

    private static void CheckInstallments(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<InstallmentSpec>?> installments)
    {
        if (installments.Value is not { } rows)
        {
            return;
        }

        if (rows.Count > ChainPlanSpec.MaxInstallments)
        {
            ContractRules.Add(failures, "installments", $"The installments field must not have more than {ChainPlanSpec.MaxInstallments.ToString(CultureInfo.InvariantCulture)} items.");
        }

        for (var index = 0; index < rows.Count; index++)
        {
            var row = rows[index];
            var prefix = "installments." + index.ToString(CultureInfo.InvariantCulture) + ".";
            ContractRules.Text(failures, prefix + "milestone_label", row.MilestoneLabel, Presence.Optional, MaxLabel);
            ContractRules.OneOf(failures, prefix + "trigger_type", row.TriggerType, Presence.Required, InstallmentTriggers.All);
            ContractRules.OneOf(failures, prefix + "calculation_mode", row.CalculationMode, Presence.Required, CalculationModes.All);
            ContractRules.Amount(failures, prefix + "percentage", row.Percentage, Presence.Optional, 0m, Hundred, minExclusive: true);
            ContractRules.Amount(failures, prefix + "amount", row.Amount, Presence.Optional, 0m, max: null, minExclusive: true);
            TwoDecimals(failures, prefix + "amount", row.Amount);
            ContractRules.OneOf(failures, prefix + "instrument_type", row.InstrumentType, Presence.Required, InstrumentTypes.All);
        }
    }

    private static void CheckContract(ICollection<ValidationFailure> failures, Optional<ContractSpec?> contract, bool required)
    {
        if (contract.Value is not { } spec)
        {
            if (required)
            {
                ContractRules.Add(failures, "contract", "The contract field is required when source type is contract.");
            }

            return;
        }

        _ = ContractRules.Filled(failures, "contract.customer_id", spec.CustomerId, required ? Presence.Required : Presence.Optional);
        ContractRules.Text(failures, "contract.number", spec.Number, Presence.Optional, 60);
        if (spec.Currency.Value is { } currency && currency.Length != 3)
        {
            ContractRules.Add(failures, "contract.currency", "The contract currency field must be 3 characters.");
        }

        if (spec.Lines.Value is not { } lines)
        {
            if (required)
            {
                ContractRules.Add(failures, "contract.lines", "The contract lines field is required when source type is contract.");
            }

            return;
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var prefix = "contract.lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            ContractRules.Text(failures, prefix + "description", lines[index].Description, Presence.Optional, 500);
            ContractRules.Amount(failures, prefix + "vat_rate", lines[index].VatRate, Presence.Required, 0m, max: Hundred);
            ContractRules.Amount(failures, prefix + "net", lines[index].Net, Presence.Required, 0m, max: null, minExclusive: true);
            TwoDecimals(failures, prefix + "net", lines[index].Net);
        }
    }

    private static void TwoDecimals(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value)
    {
        if (value.Value is { } number && decimal.Round(number, 2, MidpointRounding.AwayFromZero) != number)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must have 0-2 decimal places.");
        }
    }
}
