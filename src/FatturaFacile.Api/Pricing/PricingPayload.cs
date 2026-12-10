// <copyright file="PricingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Pricing.Items;
using FatturaFacile.Application.Pricing.MarginOverrides;
using FatturaFacile.Application.Pricing.MarginPolicies;
using FatturaFacile.Application.Pricing.Promotions;
using FatturaFacile.Application.Pricing.Resolution;
using FatturaFacile.Application.Pricing.SpecialPrices;
using FluentValidation;

namespace FatturaFacile.Api.Pricing;

/// <summary>
/// Reads the JSON bodies of the pricing endpoints, reporting values of the wrong type with the validation errors.
/// </summary>
public static class PricingPayload
{
    /// <summary>Reads the body of a price list item.</summary>
    /// <param name="listId">The price list.</param>
    /// <param name="id">The item to update, or <see langword="null"/> to add one.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SavePriceListItemCommand> ItemAsync(Guid listId, Guid? id, JsonElement body, IValidator<SavePriceListItemCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SavePriceListItemCommand(listId, id)
        {
            Fields = ReadItem(reader, body, prefix: string.Empty),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a bulk save.</summary>
    /// <param name="listId">The price list.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<BulkSavePriceListItemsCommand> BulkAsync(Guid listId, JsonElement body, IValidator<BulkSavePriceListItemsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new BulkSavePriceListItemsCommand(listId)
        {
            Items = reader.ReadArray(body, "items").Select((row, index) => ReadItem(reader, row, "items." + index.ToString(CultureInfo.InvariantCulture) + ".")),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a customer special price.</summary>
    /// <param name="id">The special price to update, or <see langword="null"/> to create one.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveSpecialPriceCommand> SpecialPriceAsync(Guid? id, JsonElement body, IValidator<SaveSpecialPriceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveSpecialPriceCommand(id)
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            ProductId = reader.ReadGuid(body, "product_id"),
            Currency = reader.ReadString(body, "currency"),
            FixedPrice = reader.ReadDecimal(body, "fixed_price"),
            DiscountCascade = reader.ReadString(body, "discount_cascade"),
            DiscountMode = reader.ReadString(body, "discount_mode"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a margin policy.</summary>
    /// <param name="id">The policy to update, or <see langword="null"/> to create one.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveMarginPolicyCommand> MarginPolicyAsync(Guid? id, JsonElement body, IValidator<SaveMarginPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveMarginPolicyCommand(id)
        {
            Scope = reader.ReadString(body, "scope"),
            ScopeId = reader.ReadGuid(body, "scope_id"),
            MinMarginPercent = reader.ReadDecimal(body, "min_margin_percent"),
            CostBasis = reader.ReadString(body, "cost_basis"),
            BlockOnViolation = reader.ReadBoolean(body, "block_on_violation"),
            RequiresApprovalRole = reader.ReadString(body, "requires_approval_role"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a promotion.</summary>
    /// <param name="id">The promotion to update, or <see langword="null"/> to create one.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SavePromotionCommand> PromotionAsync(Guid? id, JsonElement body, IValidator<SavePromotionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SavePromotionCommand(id)
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Type = reader.ReadString(body, "type"),
            Rules = reader.ReadStructure(body, "rules"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsStackable = reader.ReadBoolean(body, "is_stackable"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a price resolution.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<ResolvePricingQuery> ResolveAsync(JsonElement body, IValidator<ResolvePricingQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new ResolvePricingQuery
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            Currency = reader.ReadString(body, "currency"),
            Channel = reader.ReadString(body, "channel"),
            Date = reader.ReadDateOnly(body, "date"),
            Lines = reader.ReadArray(body, "lines").Select((row, index) => ReadResolveLine(reader, row, "lines." + index.ToString(CultureInfo.InvariantCulture) + ".")),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of a margin override approval.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ApproveMarginOverrideCommand> MarginOverrideAsync(JsonElement body, IValidator<ApproveMarginOverrideCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ApproveMarginOverrideCommand
        {
            DocumentType = reader.ReadString(body, "document_type"),
            DocumentId = reader.ReadGuid(body, "document_id"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static ResolveLineInput ReadResolveLine(JsonFieldReader reader, JsonElement row, string prefix) =>
        new()
        {
            ProductId = reader.ReadGuid(row, "product_id", prefix + "product_id"),
            Quantity = reader.ReadDecimal(row, "quantity", prefix + "quantity"),
            ManualDiscountCascade = reader.ReadString(row, "manual_discount_cascade", prefix + "manual_discount_cascade"),
        };

    private static PriceListItemFields ReadItem(JsonFieldReader reader, JsonElement body, string prefix) =>
        new()
        {
            ProductId = reader.ReadGuid(body, "product_id", prefix + "product_id"),
            Price = reader.ReadDecimal(body, "price", prefix + "price"),
            MinQuantity = reader.ReadDecimal(body, "min_quantity", prefix + "min_quantity"),
            MaxQuantity = reader.ReadDecimal(body, "max_quantity", prefix + "max_quantity"),
            DiscountCascade = reader.ReadString(body, "discount_cascade", prefix + "discount_cascade"),
            DiscountMode = reader.ReadString(body, "discount_mode", prefix + "discount_mode"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from", prefix + "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to", prefix + "valid_to"),
        };
}
