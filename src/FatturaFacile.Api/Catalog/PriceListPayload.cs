// <copyright file="PriceListPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Catalog;

/// <summary>
/// The fields of a price list request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class PriceListPayload
{
    private readonly JsonFieldReader _reader;

    private PriceListPayload(JsonFieldReader reader)
    {
        _reader = reader;
    }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public Optional<string?> Name { get; private init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; private init; }

    /// <summary>
    /// Gets the default flag.
    /// </summary>
    public Optional<bool?> IsDefault { get; private init; }

    /// <summary>
    /// Gets the activation flag.
    /// </summary>
    public Optional<bool?> IsActive { get; private init; }

    /// <summary>
    /// Gets the first day of validity.
    /// </summary>
    public Optional<DateTime?> ValidFrom { get; private init; }

    /// <summary>
    /// Gets the last day of validity.
    /// </summary>
    public Optional<DateTime?> ValidTo { get; private init; }

    /// <summary>
    /// Gets the parent list.
    /// </summary>
    public Optional<Guid?> ParentPriceListId { get; private init; }

    /// <summary>
    /// Gets the price adjustment percentage.
    /// </summary>
    public Optional<decimal?> PriceAdjustmentPercent { get; private init; }

    /// <summary>
    /// Gets the code.
    /// </summary>
    public Optional<string?> Code { get; private init; }

    /// <summary>
    /// Gets the channel.
    /// </summary>
    public Optional<string?> Channel { get; private init; }

    /// <summary>
    /// Gets the rounding mode.
    /// </summary>
    public Optional<string?> RoundingMode { get; private init; }

    /// <summary>
    /// Gets the priority.
    /// </summary>
    public Optional<int?> Priority { get; private init; }

    /// <summary>
    /// Gets the items.
    /// </summary>
    public Optional<IReadOnlyList<PriceListItemInput>?> Items { get; private init; }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static PriceListPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new PriceListPayload(reader)
        {
            Name = reader.ReadString(body, "name"),
            Currency = reader.ReadString(body, "currency"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            ValidFrom = reader.ReadDate(body, "valid_from"),
            ValidTo = reader.ReadDate(body, "valid_to"),
            ParentPriceListId = reader.ReadGuid(body, "parent_price_list_id"),
            PriceAdjustmentPercent = reader.ReadDecimal(body, "price_adjustment_percent"),
            Code = reader.ReadString(body, "code"),
            Channel = reader.ReadString(body, "channel"),
            RoundingMode = reader.ReadString(body, "rounding_mode"),
            Priority = reader.ReadInt(body, "priority"),
            Items = reader.ReadArray(body, "items").Select((item, index) => ReadItem(reader, item, index)),
        };
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SavePriceListCommand> EnsureTypesAsync(SavePriceListCommand command, IValidator<SavePriceListCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the save command.
    /// </summary>
    /// <param name="id">The list to update, or <see langword="null"/> to create one.</param>
    /// <returns>The command.</returns>
    public SavePriceListCommand ToCommand(Guid? id) => new(id)
    {
        Name = Name,
        Currency = Currency,
        IsDefault = IsDefault,
        IsActive = IsActive,
        ValidFrom = ValidFrom,
        ValidTo = ValidTo,
        ParentPriceListId = ParentPriceListId,
        PriceAdjustmentPercent = PriceAdjustmentPercent,
        Code = Code,
        Channel = Channel,
        RoundingMode = RoundingMode,
        Priority = Priority,
        Items = Items,
    };

    private static PriceListItemInput ReadItem(JsonFieldReader reader, JsonElement item, int index)
    {
        var key = "items." + index.ToString(CultureInfo.InvariantCulture);
        return new PriceListItemInput(
            reader.ReadGuid(item, "product_id", key + ".product_id").Value,
            reader.ReadDecimal(item, "price", key + ".price").Value,
            reader.ReadDecimal(item, "min_quantity", key + ".min_quantity").Value,
            reader.ReadDecimal(item, "max_quantity", key + ".max_quantity").Value,
            reader.ReadString(item, "discount_cascade", key + ".discount_cascade").Value,
            reader.ReadString(item, "discount_mode", key + ".discount_mode").Value,
            reader.ReadDate(item, "valid_from", key + ".valid_from").Value,
            reader.ReadDate(item, "valid_to", key + ".valid_to").Value);
    }
}
