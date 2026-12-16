// <copyright file="CoProductRuleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ManufacturingCosting;
using FluentValidation.Results;

namespace FatturaFacile.Application.ManufacturingCosting.Rules;

/// <summary>The rules of the allocation rule forms.</summary>
public static class CoProductRuleRules
{
    private const decimal MaxAmount = 1_000_000_000m;

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, CoProductRuleFields body)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.OneOf(failures, "product_type", body.ProductType, Presence.Required, CostingContract.ProductTypes);
        ContractRules.OneOf(failures, "allocation_method", body.AllocationMethod, Presence.Required, CostingContract.AllocationMethods);
        ContractRules.Amount(failures, "output_ratio_qty", body.OutputRatioQty, Presence.Required, 0m, 1_000_000m, minExclusive: true);
        ContractRules.Amount(failures, "unit_sales_price", body.UnitSalesPrice, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "further_processing_cost_unit", body.FurtherProcessingCostUnit, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "selling_cost_unit", body.SellingCostUnit, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "physical_basis_unit", body.PhysicalBasisUnit, Presence.Optional, 0m, MaxAmount);
        var needsShare = string.Equals(body.AllocationMethod.Value, CostingContract.FixedPercentage, StringComparison.Ordinal);
        ContractRules.Amount(failures, "fixed_percentage", body.FixedPercentage, needsShare ? Presence.Required : Presence.Optional, 0m, 100m);
    }

    /// <summary>Writes the fields on the rule, missing amounts being zero.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="body">The validated fields.</param>
    public static void Apply(CoProductAllocationRule rule, CoProductRuleFields body)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(body);
        rule.ProductType = body.ProductType.Value!;
        rule.AllocationMethod = body.AllocationMethod.Value!;
        rule.OutputRatioQty = body.OutputRatioQty.Value!.Value;
        rule.UnitSalesPrice = body.UnitSalesPrice.Value ?? 0m;
        rule.FurtherProcessingCostUnit = body.FurtherProcessingCostUnit.Value ?? 0m;
        rule.SellingCostUnit = body.SellingCostUnit.Value ?? 0m;
        rule.PhysicalBasisUnit = body.PhysicalBasisUnit.Value ?? 0m;
        rule.FixedPercentage = body.FixedPercentage.Value;
        rule.IsActive = body.IsActive.Value ?? true;
    }
}
