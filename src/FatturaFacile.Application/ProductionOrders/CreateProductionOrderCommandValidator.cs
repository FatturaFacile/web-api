// <copyright file="CreateProductionOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Validates <see cref="CreateProductionOrderCommand"/>.</summary>
public sealed class CreateProductionOrderCommandValidator : AbstractValidator<CreateProductionOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateProductionOrderCommandValidator"/> class.</summary>
    /// <param name="items">The items.</param>
    /// <param name="boms">The boms.</param>
    /// <param name="routings">The routings.</param>
    /// <param name="salesOrders">The sales orders.</param>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="projects">The projects.</param>
    public CreateProductionOrderCommandValidator(
        IRepository<ManufacturingItem> items,
        IRepository<BillOfMaterials> boms,
        IRepository<ManufacturingRouting> routings,
        IRepository<SalesOrder> salesOrders,
        IRepository<Warehouse> warehouses,
        IRepository<PrjProject> projects)
    {
        this.Check(Fields);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            await ExistsAsync(failures, "mfg_item_id", command.MfgItemId.Value, items.GetByIdAsync, cancellationToken).ConfigureAwait(false);
            await ExistsAsync(failures, "bom_id", command.BomId.Value, boms.GetByIdAsync, cancellationToken).ConfigureAwait(false);
            await ExistsAsync(failures, "routing_id", command.RoutingId.Value, routings.GetByIdAsync, cancellationToken).ConfigureAwait(false);
            await ExistsAsync(failures, "project_id", command.ProjectId.Value, projects.GetByIdAsync, cancellationToken).ConfigureAwait(false);
            await ExistsAsync(failures, "sales_order_id", command.SalesOrderId.Value, salesOrders.GetByIdAsync, cancellationToken).ConfigureAwait(false);
            await ExistsAsync(failures, "warehouse_id", command.WarehouseId.Value, warehouses.GetByIdAsync, cancellationToken).ConfigureAwait(false);
            await ExistsAsync(failures, "receipt_warehouse_id", command.ReceiptWarehouseId.Value, warehouses.GetByIdAsync, cancellationToken).ConfigureAwait(false);
        });
    }

    private static void Fields(CreateProductionOrderCommand command, ICollection<ValidationFailure> failures)
    {
        _ = ContractRules.Filled(failures, "mfg_item_id", command.MfgItemId, Presence.Required);
        ContractRules.Amount(failures, "target_quantity", command.TargetQuantity, Presence.Required, 0m, MasterDataRules.MaxAmount, minExclusive: true);
        _ = ContractRules.Filled(failures, "planned_start_date", command.PlannedStartDate, Presence.Required);
        _ = ContractRules.Filled(failures, "planned_end_date", command.PlannedEndDate, Presence.Required);
        if (command.PlannedStartDate.Value is { } from && command.PlannedEndDate.Value is { } to && to < from)
        {
            MasterDataRules.Invalid(failures, "planned_end_date");
        }

        ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 5000);
    }

    private static async Task ExistsAsync<T>(ICollection<ValidationFailure> failures, string field, Guid? id, Func<Guid, CancellationToken, Task<T?>> find, CancellationToken cancellationToken)
        where T : class
    {
        if (id is { } value && await find(value, cancellationToken).ConfigureAwait(false) is null)
        {
            MasterDataRules.Invalid(failures, field);
        }
    }
}
