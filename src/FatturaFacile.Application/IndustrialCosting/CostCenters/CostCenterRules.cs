// <copyright file="CostCenterRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.IndustrialCosting.CostCenters;

/// <summary>The rules of the cost centers.</summary>
public static class CostCenterRules
{
    private const decimal MaxMoney = 100_000_000_000m;
    private const decimal MaxHours = 100_000_000m;

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="creating">Whether the center is new.</param>
    public static void Check(ICollection<ValidationFailure> failures, CostCenterFields fields, bool creating)
    {
        ArgumentNullException.ThrowIfNull(fields);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", fields.Code, required, 40);
        ContractRules.Text(failures, "name", fields.Name, required, 160);
        ContractRules.Text(failures, "description", fields.Description, Presence.Optional, 2000);
        ContractRules.OneOf(failures, "category", fields.Category, required, CostCenterCategories.All);
        ContractRules.OneOf(failures, "sub_category", fields.SubCategory, Presence.Optional, CostCenterSubCategories.All);
        ContractRules.Text(failures, "gl_account_prefix", fields.GlAccountPrefix, Presence.Optional, 20);
        if (fields.AllocationOrder.Value is < 0 or > 100_000)
        {
            ContractRules.Add(failures, "allocation_order", "The allocation order field must be between 0 and 100000.");
        }

        CheckNumbers(failures, fields);
    }

    /// <summary>Copies the sent fields onto a center.</summary>
    /// <param name="center">The center.</param>
    /// <param name="fields">The fields.</param>
    public static void Apply(IndustrialCostCenter center, CostCenterFields fields)
    {
        ArgumentNullException.ThrowIfNull(center);
        ArgumentNullException.ThrowIfNull(fields);
        center.ParentId = fields.ParentId.Or(center.ParentId);
        center.Code = fields.Code.Or(center.Code)!;
        center.Name = fields.Name.Or(center.Name)!;
        center.Description = fields.Description.Or(center.Description);
        center.Category = fields.Category.Or(center.Category)!;
        center.SubCategory = fields.SubCategory.Or(center.SubCategory);
        center.AllocationOrder = fields.AllocationOrder.Value ?? center.AllocationOrder;
        center.MesMachineCenterId = fields.MesMachineCenterId.Or(center.MesMachineCenterId);
        center.GlAccountPrefix = fields.GlAccountPrefix.Or(center.GlAccountPrefix);
        center.IsActive = fields.IsActive.Value ?? center.IsActive;
        ApplyNumbers(center, fields);
    }

    /// <summary>Checks that the code is free and the parent is a center that does not descend from this one, then saves nothing.</summary>
    /// <param name="centers">The centers.</param>
    /// <param name="center">The center.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public static Task EnsureConsistentAsync(IRepository<IndustrialCostCenter> centers, IndustrialCostCenter center, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(centers);
        ArgumentNullException.ThrowIfNull(center);
        return CheckConsistencyAsync(centers, center, cancellationToken);
    }

    private static void CheckNumbers(ICollection<ValidationFailure> failures, CostCenterFields fields)
    {
        ContractRules.Amount(failures, "capacity_normal_hours", fields.CapacityNormalHours, Presence.Optional, 0m, MaxHours);
        ContractRules.Amount(failures, "capacity_practical_hours", fields.CapacityPracticalHours, Presence.Optional, 0m, MaxHours);
        ContractRules.Amount(failures, "fixed_cost_pool", fields.FixedCostPool, Presence.Optional, 0m, MaxMoney);
        ContractRules.Amount(failures, "variable_cost_pool", fields.VariableCostPool, Presence.Optional, 0m, MaxMoney);
        ContractRules.Amount(failures, "kalkulatorische_depreciation_delta", fields.KalkulatorischeDepreciationDelta, Presence.Optional, -MaxMoney, MaxMoney);
        ContractRules.Amount(failures, "kalkulatorische_interest_rate", fields.KalkulatorischeInterestRate, Presence.Optional, 0m, 1m);
        ContractRules.Amount(failures, "invested_capital_base", fields.InvestedCapitalBase, Presence.Optional, 0m, MaxMoney);
        ContractRules.Amount(failures, "standard_hourly_rate", fields.StandardHourlyRate, Presence.Optional, 0m, 1_000_000m);
    }

    private static void ApplyNumbers(IndustrialCostCenter center, CostCenterFields fields)
    {
        center.CapacityNormalHours = fields.CapacityNormalHours.Value ?? center.CapacityNormalHours;
        center.CapacityPracticalHours = fields.CapacityPracticalHours.Value ?? center.CapacityPracticalHours;
        center.FixedCostPool = fields.FixedCostPool.Value ?? center.FixedCostPool;
        center.VariableCostPool = fields.VariableCostPool.Value ?? center.VariableCostPool;
        center.KalkulatorischeDepreciationDelta = fields.KalkulatorischeDepreciationDelta.Value ?? center.KalkulatorischeDepreciationDelta;
        center.KalkulatorischeInterestRate = fields.KalkulatorischeInterestRate.Value ?? center.KalkulatorischeInterestRate;
        center.InvestedCapitalBase = fields.InvestedCapitalBase.Value ?? center.InvestedCapitalBase;
        center.StandardHourlyRate = fields.StandardHourlyRate.Value ?? center.StandardHourlyRate;
    }

    private static async Task CheckConsistencyAsync(IRepository<IndustrialCostCenter> centers, IndustrialCostCenter center, CancellationToken cancellationToken)
    {
        var id = center.Id;
        var code = center.Code;
        if (await centers.AnyAsync(c => c.Code == code && c.Id != id, cancellationToken).ConfigureAwait(false))
        {
            throw IndustrialCostingErrors.CenterCodeTaken();
        }

        var seen = new HashSet<Guid> { id };
        var parentId = center.ParentId;
        while (parentId is { } next)
        {
            if (!seen.Add(next))
            {
                throw IndustrialCostingErrors.Cycle();
            }

            var parent = await centers.GetByIdAsync(next, cancellationToken).ConfigureAwait(false) ?? throw IndustrialCostingErrors.ParentMissing();
            parentId = parent.ParentId;
        }
    }
}
