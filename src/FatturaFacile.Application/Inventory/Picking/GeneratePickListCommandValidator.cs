// <copyright file="GeneratePickListCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Validates <see cref="GeneratePickListCommand"/>. Reservations are not ported, so a reservation id is always an unknown reference.
/// </summary>
public sealed class GeneratePickListCommandValidator : AbstractValidator<GeneratePickListCommand>
{
    /// <summary>
    /// The smallest quantity of a request.
    /// </summary>
    public const decimal MinimumQuantity = 0.0001m;

    private readonly IRepository<StockItem> _items;
    private readonly IRepository<StockLot> _lots;

    /// <summary>
    /// Initializes a new instance of the <see cref="GeneratePickListCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="items">The stock items.</param>
    /// <param name="lots">The stock lots.</param>
    public GeneratePickListCommandValidator(IRepository<Warehouse> warehouses, IRepository<StockItem> items, IRepository<StockLot> lots)
    {
        _items = items;
        _lots = lots;
        this.Required(c => c.WarehouseId.Value, "warehouse_id");
        this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses);
        this.MaxLength(c => c.OriginDocumentType.Value, "origin_document_type", StockPickList.OriginTypeMaxLength);
        _ = RuleFor(c => c.Items.Value)
            .Must(requests => requests is { Count: > 0 })
            .WithMessage("The items field is required.")
            .OverridePropertyName("items");
        _ = RuleFor(c => c).CustomAsync(ValidateItemsAsync);
    }

    private static string Missing(string path) => $"The {InventoryRules.Label(path)} field is required.";

    private static string Unknown(string path) => $"The selected {InventoryRules.Label(path)} is invalid.";

    private static void ValidateReference(ValidationContext<GeneratePickListCommand> context, string path, Guid? id, HashSet<Guid> known, bool required)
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

    private async Task ValidateItemsAsync(GeneratePickListCommand command, ValidationContext<GeneratePickListCommand> context, CancellationToken cancellationToken)
    {
        if (command.Items.Value is not { Count: > 0 } requests)
        {
            return;
        }

        var itemIds = requests.Where(r => r.StockItemId.Value is not null).Select(r => r.StockItemId.Value!.Value).Distinct().ToArray();
        var lotIds = requests.Where(r => r.LotId.Value is not null).Select(r => r.LotId.Value!.Value).Distinct().ToArray();
        var knownItems = (await _items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).Select(i => i.Id).ToHashSet();
        var knownLots = (await _lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).Select(l => l.Id).ToHashSet();
        for (var index = 0; index < requests.Count; index++)
        {
            var request = requests[index];
            var prefix = "items." + index.ToString(CultureInfo.InvariantCulture) + ".";
            ValidateReference(context, prefix + "stock_item_id", request.StockItemId.Value, knownItems, required: true);
            ValidateReference(context, prefix + "lot_id", request.LotId.Value, knownLots, required: false);
            ValidateReference(context, prefix + "reservation_id", request.ReservationId.Value, [], required: false);
            var quantityPath = prefix + "quantity";
            if (request.Quantity.Value is not { } quantity)
            {
                context.AddFailure(quantityPath, Missing(quantityPath));
            }
            else if (quantity < MinimumQuantity)
            {
                context.AddFailure(quantityPath, $"The {InventoryRules.Label(quantityPath)} field must be at least {MinimumQuantity.ToString(CultureInfo.InvariantCulture)}.");
            }
        }
    }
}
