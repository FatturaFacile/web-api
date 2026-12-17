// <copyright file="SaveMpsScheduleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.MasterSchedule.Schedules;

/// <summary>Validates <see cref="SaveMpsScheduleCommand"/>.</summary>
public sealed class SaveMpsScheduleCommandValidator : AbstractValidator<SaveMpsScheduleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveMpsScheduleCommandValidator"/> class.</summary>
    /// <param name="items">The items.</param>
    /// <param name="warehouses">The warehouses.</param>
    public SaveMpsScheduleCommandValidator(IRepository<ManufacturingItem> items, IRepository<Warehouse> warehouses)
    {
        this.Check(Fields);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.MfgItemId is { } item && !await items.AnyAsync(i => i.Id == item, cancellationToken).ConfigureAwait(false))
            {
                failures.Add(new ValidationFailure("mfg_item_id", "The selected item is invalid."));
            }

            if (command.WarehouseId is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
            {
                failures.Add(new ValidationFailure("warehouse_id", "The selected warehouse is invalid."));
            }
        });
    }

    private static void Fields(SaveMpsScheduleCommand command, ICollection<ValidationFailure> failures)
    {
        Require(failures, "mfg_item_id", command.MfgItemId is not null);
        Require(failures, "lot_sizing_policy", MpsVocabulary.Policies.Contains(command.LotSizingPolicy, StringComparer.Ordinal));
        Require(failures, "fixed_order_qty", command.FixedOrderQty is null or >= 0m);
        Require(failures, "eoq_qty", command.EoqQty is null or >= 0m);
        Require(failures, "period_order_buckets", command.PeriodOrderBuckets is null or (>= 1 and <= 52));
        Require(failures, "minimum_order_qty", command.MinimumOrderQty is null or >= 0m);
        Require(failures, "order_multiple_qty", command.OrderMultipleQty is null or >= 0m);
        Require(failures, "lead_time_days", command.LeadTimeDays is null or (>= 0 and <= 3650));
        Require(failures, "safety_stock_qty", command.SafetyStockQty is null or >= 0m);
        Require(failures, "initial_on_hand_qty", command.InitialOnHandQty is null or >= 0m);
        Require(failures, "sales_quota_share_pct", command.SalesQuotaSharePct is null or (>= 0m and <= 100m));
    }

    private static void Require(ICollection<ValidationFailure> failures, string field, bool valid)
    {
        if (!valid)
        {
            failures.Add(new ValidationFailure(field, $"The {field.Replace('_', ' ')} is invalid."));
        }
    }
}
