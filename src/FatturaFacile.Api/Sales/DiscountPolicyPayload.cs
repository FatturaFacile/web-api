// <copyright file="DiscountPolicyPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Pricing;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The fields of a discount policy request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class DiscountPolicyPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveDiscountPolicyCommand _template;

    private DiscountPolicyPayload(JsonFieldReader reader, SaveDiscountPolicyCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static DiscountPolicyPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new SaveDiscountPolicyCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            DiscountType = reader.ReadString(body, "discount_type"),
            Value = reader.ReadDecimal(body, "value"),
            MinOrderAmount = reader.ReadDecimal(body, "min_order_amount"),
            MinQuantity = reader.ReadDecimal(body, "min_quantity"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Priority = reader.ReadInt(body, "priority"),
            IsStackable = reader.ReadBoolean(body, "is_stackable"),
            AutoApply = reader.ReadBoolean(body, "auto_apply"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            Rules = reader.ReadArray(body, "rules").Select((item, index) => ReadRule(reader, item, index)),
        };
        return new DiscountPolicyPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveDiscountPolicyCommand> EnsureTypesAsync(SaveDiscountPolicyCommand command, IValidator<SaveDiscountPolicyCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the save command.
    /// </summary>
    /// <param name="id">The policy to update, or <see langword="null"/> to create one.</param>
    /// <returns>The command.</returns>
    public SaveDiscountPolicyCommand ToCommand(Guid? id) => _template with { Id = id };

    private static DiscountPolicyRuleInput ReadRule(JsonFieldReader reader, JsonElement rule, int index)
    {
        var key = "rules." + index.ToString(CultureInfo.InvariantCulture);
        return new DiscountPolicyRuleInput(
            reader.ReadGuid(rule, "product_id", key + ".product_id").Value,
            reader.ReadGuid(rule, "customer_group_id", key + ".customer_group_id").Value,
            reader.ReadGuid(rule, "contact_id", key + ".contact_id").Value,
            reader.ReadDecimal(rule, "min_threshold", key + ".min_threshold").Value,
            reader.ReadDecimal(rule, "discount_percent", key + ".discount_percent").Value,
            reader.ReadDecimal(rule, "discount_fixed_amount", key + ".discount_fixed_amount").Value);
    }
}
