// <copyright file="ActivityPoolRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FluentValidation.Results;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>The rules of the activity pools.</summary>
public static class ActivityPoolRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="creating">Whether the pool is new.</param>
    public static void Check(ICollection<ValidationFailure> failures, ActivityPoolFields fields, bool creating)
    {
        ArgumentNullException.ThrowIfNull(fields);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", fields.Code, required, 40);
        ContractRules.Text(failures, "name", fields.Name, required, 160);
        ContractRules.OneOf(failures, "activity_type", fields.ActivityType, required, ActivityTypes.All);
        ContractRules.Amount(failures, "total_activity_cost", fields.TotalActivityCost, Presence.Optional, 0m, 100_000_000_000m);
        ContractRules.Amount(failures, "total_driver_volume", fields.TotalDriverVolume, Presence.Optional, 0m, 1_000_000_000_000m);
        ContractRules.Amount(failures, "standard_rate_per_driver_unit", fields.StandardRatePerDriverUnit, Presence.Optional, 0m, 1_000_000_000m);
    }

    /// <summary>Copies the sent fields onto a pool and recomputes its rate.</summary>
    /// <param name="pool">The pool.</param>
    /// <param name="fields">The fields.</param>
    public static void Apply(AbcActivityPool pool, ActivityPoolFields fields)
    {
        ArgumentNullException.ThrowIfNull(pool);
        ArgumentNullException.ThrowIfNull(fields);
        pool.CostCenterId = fields.CostCenterId.Or(pool.CostCenterId);
        pool.Code = fields.Code.Or(pool.Code)!;
        pool.Name = fields.Name.Or(pool.Name)!;
        pool.ActivityType = fields.ActivityType.Or(pool.ActivityType)!;
        pool.DriverId = fields.DriverId.Or(pool.DriverId);
        pool.TotalActivityCost = fields.TotalActivityCost.Value ?? pool.TotalActivityCost;
        pool.TotalDriverVolume = fields.TotalDriverVolume.Value ?? pool.TotalDriverVolume;
        pool.StandardRatePerDriverUnit = fields.StandardRatePerDriverUnit.Value ?? pool.StandardRatePerDriverUnit;
        pool.CalculatedRatePerDriverUnit = ActivityCostMath.PoolRate(pool.TotalActivityCost, pool.TotalDriverVolume);
    }
}
