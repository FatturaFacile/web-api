// <copyright file="CreateTransferOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Validates <see cref="CreateTransferOrderCommand"/>.
/// </summary>
public sealed class CreateTransferOrderCommandValidator : AbstractValidator<CreateTransferOrderCommand>
{
    private const int MaxLines = 500;

    private readonly IRepository<StockItem> _items;
    private readonly IRepository<StockLot> _lots;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateTransferOrderCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="items">The stock items.</param>
    /// <param name="lots">The stock lots.</param>
    public CreateTransferOrderCommandValidator(IRepository<Warehouse> warehouses, IRepository<StockItem> items, IRepository<StockLot> lots)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(lots);
        _items = items;
        _lots = lots;
        this.Required(c => c.SourceWarehouseId.Value, "source_warehouse_id");
        this.Exists(c => c.SourceWarehouseId.Value, "source_warehouse_id", warehouses);
        this.Required(c => c.DestinationWarehouseId.Value, "destination_warehouse_id");
        this.Exists(c => c.DestinationWarehouseId.Value, "destination_warehouse_id", warehouses);
        _ = RuleFor(c => c.DestinationWarehouseId.Value)
            .Must((command, destination) => destination is null || command.SourceWarehouseId.Value is null || destination != command.SourceWarehouseId.Value)
            .WithMessage("The destination warehouse id and source warehouse id must be different.")
            .OverridePropertyName("destination_warehouse_id");
        this.MaxLength(c => c.Notes.Value, "notes", TransferOrder.NotesMaxLength);
        _ = RuleFor(c => c.Lines.Value)
            .Must(lines => lines is { Count: > 0 })
            .WithMessage("The lines field is required.")
            .OverridePropertyName("lines");
        _ = RuleFor(c => c.Lines.Value)
            .Must(lines => lines is null || lines.Count <= MaxLines)
            .WithMessage($"The lines field must not have more than {MaxLines.ToString(CultureInfo.InvariantCulture)} items.")
            .OverridePropertyName("lines");
        _ = RuleFor(c => c).CustomAsync(ValidateLinesAsync);
    }

    private static string Missing(string path) => $"The {InventoryRules.Label(path)} field is required.";

    private static string Invalid(string path) => $"The selected {InventoryRules.Label(path)} is invalid.";

    private async Task ValidateLinesAsync(CreateTransferOrderCommand command, ValidationContext<CreateTransferOrderCommand> context, CancellationToken cancellationToken)
    {
        if (command.Lines.Value is not { Count: > 0 } lines)
        {
            return;
        }

        var itemIds = lines.Where(l => l.StockItemId.Value is not null).Select(l => l.StockItemId.Value!.Value).Distinct().ToArray();
        var lotIds = lines.Where(l => l.LotId.Value is not null).Select(l => l.LotId.Value!.Value).Distinct().ToArray();
        var knownItems = (await _items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).Select(i => i.Id).ToHashSet();
        var knownLots = (await _lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).Select(l => l.Id).ToHashSet();
        for (var index = 0; index < lines.Count; index++)
        {
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var line = lines[index];
            if (line.StockItemId.Value is not { } itemId)
            {
                context.AddFailure(prefix + "stock_item_id", Missing(prefix + "stock_item_id"));
            }
            else if (!knownItems.Contains(itemId))
            {
                context.AddFailure(prefix + "stock_item_id", Invalid(prefix + "stock_item_id"));
            }

            if (line.LotId.Value is { } lotId && !knownLots.Contains(lotId))
            {
                context.AddFailure(prefix + "lot_id", Invalid(prefix + "lot_id"));
            }

            if (line.Quantity.Value is not { } quantity)
            {
                context.AddFailure(prefix + "quantity", Missing(prefix + "quantity"));
            }
            else if (quantity <= 0m)
            {
                context.AddFailure(prefix + "quantity", $"The {InventoryRules.Label(prefix + "quantity")} field must be greater than 0.");
            }
        }
    }
}
