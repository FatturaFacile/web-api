// <copyright file="PackingPayloads.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Packing;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the JSON body of the packing list route, reporting values of the wrong type with the validation errors.
/// </summary>
public static class PackingPayloads
{
    /// <summary>Reads the body of a packing list.</summary>
    /// <param name="pickListId">The pick list.</param>
    /// <param name="body">The body (may be empty).</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePackingListCommand> CreateAsync(Guid pickListId, JsonElement? body, IValidator<CreatePackingListCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        if (body is not { ValueKind: JsonValueKind.Object } json)
        {
            return reader.EnsureTypesAsync(new CreatePackingListCommand(pickListId), validator, cancellationToken);
        }

        var packages = reader.ReadArray(json, "packages");
        var command = new CreatePackingListCommand(pickListId)
        {
            DeliveryNoteId = reader.ReadGuid(json, "delivery_note_id"),
            Packages = packages.HasValue && packages.Value is not null
                ? new Optional<IReadOnlyList<PackingPackageInput>?>([.. packages.Value.Select((package, index) => Package(package, index, reader))])
                : default,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static PackingPackageInput Package(JsonElement element, int index, JsonFieldReader reader)
    {
        var prefix = "packages." + index.ToString(CultureInfo.InvariantCulture) + ".";
        var items = reader.ReadArray(element, "items", prefix + "items");
        var contents = items.HasValue && items.Value is not null
            ? new Optional<IReadOnlyList<PackingPackageItemInput>?>([.. items.Value.Select((item, position) => Item(item, prefix + "items." + position.ToString(CultureInfo.InvariantCulture) + ".", reader))])
            : default;
        var type = reader.ReadString(element, "package_type", prefix + "package_type");
        var tare = reader.ReadDecimal(element, "tare_weight_kg", prefix + "tare_weight_kg");
        return new PackingPackageInput(type, tare, contents);
    }

    private static PackingPackageItemInput Item(JsonElement element, string path, JsonFieldReader reader) =>
        new(
            reader.ReadGuid(element, "stock_item_id", path + "stock_item_id"),
            reader.ReadGuid(element, "lot_id", path + "lot_id"),
            reader.ReadDecimal(element, "quantity", path + "quantity"));
}
