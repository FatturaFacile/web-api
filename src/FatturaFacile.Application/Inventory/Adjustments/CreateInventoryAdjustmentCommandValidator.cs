// <copyright file="CreateInventoryAdjustmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// Validates <see cref="CreateInventoryAdjustmentCommand"/> (the legacy "StoreInventoryAdjustmentRequest").
/// </summary>
public sealed class CreateInventoryAdjustmentCommandValidator : AbstractValidator<CreateInventoryAdjustmentCommand>
{
    private readonly IRepository<StockItem> _items;
    private readonly IRepository<WarehouseBin> _bins;
    private readonly IRepository<StockLot> _lots;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateInventoryAdjustmentCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="items">The stock items.</param>
    /// <param name="bins">The bins.</param>
    /// <param name="lots">The lots.</param>
    public CreateInventoryAdjustmentCommandValidator(IRepository<Warehouse> warehouses, IRepository<StockItem> items, IRepository<WarehouseBin> bins, IRepository<StockLot> lots)
    {
        _items = items;
        _bins = bins;
        _lots = lots;

        this.Required(c => c.WarehouseId.Value, "warehouse_id");
        this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses);
        this.Required(c => c.Reason.Value, "reason");
        this.OneOf(c => c.Reason.Value, "reason", InventoryAdjustment.Reasons);
        this.MaxLength(c => c.Notes.Value, "notes", InventoryAdjustment.NotesMaxLength);
        _ = RuleFor(c => c.Lines.Value)
            .Must(lines => lines is { Count: > 0 })
            .WithMessage("The lines field is required.")
            .OverridePropertyName("lines");
        _ = RuleFor(c => c).CustomAsync(ValidateLinesAsync);
    }

    private static string Missing(string path) => $"The {InventoryRules.Label(path)} field is required.";

    private static string Unknown(string path) => $"The selected {InventoryRules.Label(path)} is invalid.";

    private static void ValidateReference(ValidationContext<CreateInventoryAdjustmentCommand> context, string path, Guid? id, HashSet<Guid> known, bool required)
    {
        if (id is null)
        {
            if (required)
            {
                context.AddFailure(path, Missing(path));
            }

            return;
        }

        if (!known.Contains(id.Value))
        {
            context.AddFailure(path, Unknown(path));
        }
    }

    private static void ValidateAmounts(ValidationContext<CreateInventoryAdjustmentCommand> context, string prefix, AdjustmentLineInput line)
    {
        var deltaPath = prefix + "quantity_delta";
        if (line.QuantityDelta.Value is not { } delta)
        {
            context.AddFailure(deltaPath, Missing(deltaPath));
        }
        else if (delta == 0m)
        {
            context.AddFailure(deltaPath, Unknown(deltaPath));
        }

        var costPath = prefix + "unit_cost";
        if (line.UnitCost.Value is not { } cost)
        {
            context.AddFailure(costPath, Missing(costPath));
        }
        else if (cost < 0m)
        {
            context.AddFailure(costPath, $"The {InventoryRules.Label(costPath)} field must be at least 0.");
        }
    }

    private async Task ValidateLinesAsync(CreateInventoryAdjustmentCommand command, ValidationContext<CreateInventoryAdjustmentCommand> context, CancellationToken cancellationToken)
    {
        if (command.Lines.Value is not { Count: > 0 } lines)
        {
            return;
        }

        var itemIds = lines.Where(l => l.StockItemId.Value is not null).Select(l => l.StockItemId.Value!.Value).Distinct().ToArray();
        var binIds = lines.Where(l => l.WarehouseBinId.Value is not null).Select(l => l.WarehouseBinId.Value!.Value).Distinct().ToArray();
        var lotIds = lines.Where(l => l.LotId.Value is not null).Select(l => l.LotId.Value!.Value).Distinct().ToArray();
        var knownItems = (await _items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).Select(i => i.Id).ToHashSet();
        var knownBins = (await _bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).Select(b => b.Id).ToHashSet();
        var knownLots = (await _lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).Select(l => l.Id).ToHashSet();

        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            ValidateReference(context, prefix + "stock_item_id", line.StockItemId.Value, knownItems, required: true);
            ValidateReference(context, prefix + "warehouse_bin_id", line.WarehouseBinId.Value, knownBins, required: true);
            ValidateReference(context, prefix + "lot_id", line.LotId.Value, knownLots, required: false);
            ValidateAmounts(context, prefix, line);
        }
    }
}
