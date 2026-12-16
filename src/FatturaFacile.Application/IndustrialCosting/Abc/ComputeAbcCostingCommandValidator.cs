// <copyright file="ComputeAbcCostingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Validates <see cref="ComputeAbcCostingCommand"/>.</summary>
public sealed class ComputeAbcCostingCommandValidator : AbstractValidator<ComputeAbcCostingCommand>
{
    private const int MaxItems = 500;
    private const int MaxConsumptions = 50;

    /// <summary>Initializes a new instance of the <see cref="ComputeAbcCostingCommandValidator"/> class.</summary>
    public ComputeAbcCostingCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "accounting_standard", command.AccountingStandard, Presence.Required, AccountingStandards.All);
            if (command.Items.Count is 0 or > MaxItems)
            {
                ContractRules.Add(failures, "items", "The items field must have between 1 and 500 items.");
                return;
            }

            for (var index = 0; index < command.Items.Count; index++)
            {
                CheckItem(failures, "items." + index.ToString(CultureInfo.InvariantCulture) + ".", command.Items[index]);
            }
        });
    }

    private static void CheckItem(ICollection<ValidationFailure> failures, string prefix, AbcItemInput item)
    {
        ContractRules.Amount(failures, prefix + "quantity", item.Quantity, Presence.Required, 0.000001m, 1_000_000_000m);
        ContractRules.Amount(failures, prefix + "selling_price", item.SellingPrice, Presence.Optional, 0m, 1_000_000_000m);
        ContractRules.Amount(failures, prefix + "direct_material", item.DirectMaterial, Presence.Optional, 0m, 100_000_000_000m);
        ContractRules.Amount(failures, prefix + "direct_labor", item.DirectLabor, Presence.Optional, 0m, 100_000_000_000m);
        ContractRules.Amount(failures, prefix + "direct_machine", item.DirectMachine, Presence.Optional, 0m, 100_000_000_000m);
        ContractRules.Amount(failures, prefix + "sub_activity_cost", item.SubActivityCost, Presence.Optional, 0m, 100_000_000_000m);
        ContractRules.Text(failures, prefix + "product_family", item.ProductFamily, Presence.Optional, 80);
        ContractRules.Text(failures, prefix + "lot_number", item.LotNumber, Presence.Optional, 60);
        if (item.Consumption.Count > MaxConsumptions)
        {
            ContractRules.Add(failures, prefix + "consumption", "The consumption field must not have more than 50 items.");
            return;
        }

        for (var index = 0; index < item.Consumption.Count; index++)
        {
            var row = prefix + "consumption." + index.ToString(CultureInfo.InvariantCulture) + ".";
            ContractRules.Text(failures, row + "pool_code", item.Consumption[index].PoolCode, Presence.Required, 40);
            ContractRules.Amount(failures, row + "driver_volume", item.Consumption[index].DriverVolume, Presence.Required, 0m, 1_000_000_000_000m);
        }
    }
}
