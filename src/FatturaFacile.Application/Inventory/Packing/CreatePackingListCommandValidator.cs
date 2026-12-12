// <copyright file="CreatePackingListCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// Validates <see cref="CreatePackingListCommand"/>.
/// </summary>
public sealed class CreatePackingListCommandValidator : AbstractValidator<CreatePackingListCommand>
{
    /// <summary>
    /// The smallest quantity of a package content.
    /// </summary>
    public const decimal MinimumQuantity = 0.0001m;

    private readonly IRepository<StockItem> _items;
    private readonly IRepository<StockLot> _lots;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePackingListCommandValidator"/> class.
    /// </summary>
    /// <param name="notes">The delivery notes.</param>
    /// <param name="items">The stock items.</param>
    /// <param name="lots">The stock lots.</param>
    public CreatePackingListCommandValidator(IRepository<DeliveryNote> notes, IRepository<StockItem> items, IRepository<StockLot> lots)
    {
        _items = items;
        _lots = lots;
        this.Exists(c => c.DeliveryNoteId.Value, "delivery_note_id", notes);
        _ = RuleFor(c => c.Packages.Value)
            .Must(packages => packages is null || packages.Count > 0)
            .WithMessage("The packages field must have at least 1 items.")
            .OverridePropertyName("packages");
        _ = RuleFor(c => c).CustomAsync(ValidatePackagesAsync);
    }

    private static string Missing(string path) => $"The {InventoryRules.Label(path)} field is required.";

    private static string Unknown(string path) => $"The selected {InventoryRules.Label(path)} is invalid.";

    private static void ValidateReference(ValidationContext<CreatePackingListCommand> context, string path, Guid? id, HashSet<Guid> known, bool required)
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

    private static void ValidatePackage(ValidationContext<CreatePackingListCommand> context, PackingPackageInput package, string prefix)
    {
        var typePath = prefix + "package_type";
        if (package.PackageType.Value is not { } type)
        {
            context.AddFailure(typePath, Missing(typePath));
        }
        else if (!StockPackage.Types.Contains(type, StringComparer.Ordinal))
        {
            context.AddFailure(typePath, Unknown(typePath));
        }

        if (package.TareWeightKg.Value is < 0m)
        {
            var tarePath = prefix + "tare_weight_kg";
            context.AddFailure(tarePath, $"The {InventoryRules.Label(tarePath)} field must be at least 0.");
        }

        if (package.Items.Value is not { Count: > 0 })
        {
            var itemsPath = prefix + "items";
            context.AddFailure(itemsPath, Missing(itemsPath));
        }
    }

    private async Task ValidatePackagesAsync(CreatePackingListCommand command, ValidationContext<CreatePackingListCommand> context, CancellationToken cancellationToken)
    {
        if (command.Packages.Value is not { Count: > 0 } packages)
        {
            return;
        }

        var contents = packages.Where(p => p.Items.Value is not null).SelectMany(p => p.Items.Value!).ToList();
        var itemIds = contents.Where(i => i.StockItemId.Value is not null).Select(i => i.StockItemId.Value!.Value).Distinct().ToArray();
        var lotIds = contents.Where(i => i.LotId.Value is not null).Select(i => i.LotId.Value!.Value).Distinct().ToArray();
        var knownItems = (await _items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).Select(i => i.Id).ToHashSet();
        var knownLots = (await _lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).Select(l => l.Id).ToHashSet();
        for (var index = 0; index < packages.Count; index++)
        {
            var prefix = "packages." + index.ToString(CultureInfo.InvariantCulture) + ".";
            ValidatePackage(context, packages[index], prefix);
            var lines = packages[index].Items.Value ?? [];
            for (var position = 0; position < lines.Count; position++)
            {
                var line = lines[position];
                var path = prefix + "items." + position.ToString(CultureInfo.InvariantCulture) + ".";
                ValidateReference(context, path + "stock_item_id", line.StockItemId.Value, knownItems, required: true);
                ValidateReference(context, path + "lot_id", line.LotId.Value, knownLots, required: false);
                var quantityPath = path + "quantity";
                if (line.Quantity.Value is not { } quantity)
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
}
