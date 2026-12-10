// <copyright file="GenerateVariantsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Variants;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// The fields of a variant generation request body (an attribute matrix and options), read with partial-update semantics.
/// </summary>
public sealed class GenerateVariantsPayload
{
    private readonly JsonFieldReader _reader;
    private readonly GenerateProductVariantsCommand _template;

    private GenerateVariantsPayload(JsonFieldReader reader, GenerateProductVariantsCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="parentId">The parent product.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static GenerateVariantsPayload Parse(JsonElement body, Guid parentId)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateProductVariantsCommand(parentId)
        {
            Attributes = reader.ReadObject(body, "attributes"),
            PriceModifier = ReadModifier(reader, body),
            AutoGenerateSku = reader.ReadBoolean(body, "auto_generate_sku"),
            GenerateBarcode = reader.ReadBoolean(body, "generate_barcode"),
            BarcodeType = reader.ReadString(body, "barcode_type"),
            DiscontinueOnZeroStock = reader.ReadBoolean(body, VariantAttributes.DiscontinueFlag),
            MinStock = reader.ReadDecimal(body, "min_stock"),
        };
        return new GenerateVariantsPayload(reader, command);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<GenerateProductVariantsCommand> EnsureTypesAsync(IValidator<GenerateProductVariantsCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template, validator, cancellationToken);

    private static Optional<PriceModifier?> ReadModifier(JsonFieldReader reader, JsonElement body)
    {
        var modifier = reader.ReadStructure(body, "price_modifier");
        return modifier.HasValue ? ModifierOf(reader, modifier.Value) : default;
    }

    private static Optional<PriceModifier?> ModifierOf(JsonFieldReader reader, JsonElement? value) =>
        value is { ValueKind: JsonValueKind.Object } section && section.GetPropertyCount() > 0
            ? new Optional<PriceModifier?>(new PriceModifier(
                reader.ReadString(section, "type", "price_modifier.type").Value,
                reader.ReadDecimal(section, "value", "price_modifier.value").Value))
            : new Optional<PriceModifier?>(value: null);
}
