// <copyright file="GenerateWipValuationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.IndustrialCosting.Wip;

/// <summary>Validates <see cref="GenerateWipValuationCommand"/>.</summary>
public sealed class GenerateWipValuationCommandValidator : AbstractValidator<GenerateWipValuationCommand>
{
    private const int MaxLines = 5000;

    /// <summary>Initializes a new instance of the <see cref="GenerateWipValuationCommandValidator"/> class.</summary>
    public GenerateWipValuationCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ClmValidation.Whole(failures, "period_year", command.PeriodYear, Presence.Required, 2000, 2100);
            ClmValidation.Whole(failures, "period_month", command.PeriodMonth, Presence.Required, 1, 12);
            ContractRules.OneOf(failures, "accounting_standard", command.AccountingStandard, Presence.Required, AccountingStandards.All);
            if (command.Lines.Count is 0 or > MaxLines)
            {
                ContractRules.Add(failures, "lines", "The lines field must have between 1 and 5000 items.");
                return;
            }

            for (var index = 0; index < command.Lines.Count; index++)
            {
                CheckLine(failures, "lines." + index.ToString(CultureInfo.InvariantCulture) + ".", command.Lines[index]);
            }
        });
    }

    private static void CheckLine(ICollection<ValidationFailure> failures, string prefix, WipLineInput line)
    {
        ContractRules.OneOf(failures, prefix + "item_type", line.ItemType, Presence.Required, WipItemTypes.All);
        ContractRules.Amount(failures, prefix + "quantity", line.Quantity, Presence.Required, 0m, 1_000_000_000m);
        ContractRules.Amount(failures, prefix + "completion_percentage", line.CompletionPercentage, Presence.Optional, 0m, 100m);
        ContractRules.Amount(failures, prefix + "direct_cost_unit", line.DirectCostUnit, Presence.Optional, 0m, 1_000_000_000m);
        ContractRules.Amount(failures, prefix + "fixed_overhead_unit", line.FixedOverheadUnit, Presence.Optional, 0m, 1_000_000_000m);
        ContractRules.Amount(failures, prefix + "variable_overhead_unit", line.VariableOverheadUnit, Presence.Optional, 0m, 1_000_000_000m);
        ContractRules.Amount(failures, prefix + "capacity_utilization", line.CapacityUtilization, Presence.Optional, 0m, 10m);
        ContractRules.Amount(failures, prefix + "admin_commercial_unit", line.AdminCommercialUnit, Presence.Optional, 0m, 1_000_000_000m);
        ContractRules.Text(failures, prefix + "product_label", line.ProductLabel, Presence.Optional, 160);
    }
}
