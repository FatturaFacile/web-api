// <copyright file="ManufacturingCostingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ManufacturingCosting.Orders;
using FatturaFacile.Application.ManufacturingCosting.Rules;
using FatturaFacile.Application.ManufacturingCosting.Versions;
using FluentValidation;

namespace FatturaFacile.Api.ManufacturingCosting;

/// <summary>Reads the bodies of the manufacturing costing forms, reporting wrong JSON types together with the rule violations.</summary>
public static class ManufacturingCostingPayload
{
    /// <summary>Reads a new version.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateRollupVersionCommand> VersionAsync(JsonElement body, IValidator<CreateRollupVersionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRollupVersionCommand
        {
            Code = reader.ReadString(body, "code"),
            CurrencyCode = reader.ReadString(body, "currency_code"),
            Name = reader.ReadString(body, "name"),
            FiscalYear = reader.ReadInt(body, "fiscal_year"),
            EffectiveFrom = reader.ReadDateOnly(body, "effective_from"),
            EffectiveTo = reader.ReadDateOnly(body, "effective_to"),
            ValuationStandard = reader.ReadString(body, "valuation_standard"),
            ItemIds = reader.ReadStringList(body, "item_ids"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the recalculation of a version.</summary>
    /// <param name="id">The version.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateRollupVersionCommand> VersionChangeAsync(Guid id, JsonElement body, IValidator<UpdateRollupVersionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateRollupVersionCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            FiscalYear = reader.ReadInt(body, "fiscal_year"),
            EffectiveFrom = reader.ReadDateOnly(body, "effective_from"),
            EffectiveTo = reader.ReadDateOnly(body, "effective_to"),
            ValuationStandard = reader.ReadString(body, "valuation_standard"),
            ItemIds = reader.ReadStringList(body, "item_ids"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a manual posting.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<PostOrderEntryCommand> EntryAsync(Guid orderId, JsonElement body, IValidator<PostOrderEntryCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PostOrderEntryCommand
        {
            OrderId = orderId,
            EntryType = reader.ReadString(body, "entry_type"),
            Amount = reader.ReadDecimal(body, "amount"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            Minutes = reader.ReadDecimal(body, "minutes"),
            StandardRate = reader.ReadDecimal(body, "standard_rate"),
            PostingDate = reader.ReadDateOnly(body, "posting_date"),
            MfgItemId = reader.ReadGuid(body, "mfg_item_id"),
            WorkCenterId = reader.ReadGuid(body, "work_center_id"),
            Description = reader.ReadString(body, "description"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the settings of a ledger.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateOrderLedgerCommand> LedgerAsync(Guid orderId, JsonElement body, IValidator<UpdateOrderLedgerCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateOrderLedgerCommand
        {
            OrderId = orderId,
            ValuationMethod = reader.ReadString(body, "valuation_method"),
            PostToGl = reader.ReadBoolean(body, "post_to_gl"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the options of a settlement preview.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated query.</returns>
    public static Task<PreviewSettlementQuery> PreviewAsync(Guid orderId, JsonElement body, IValidator<PreviewSettlementQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewSettlementQuery
        {
            OrderId = orderId,
            ValuationMethod = reader.ReadString(body, "valuation_method"),
            PostingDate = reader.ReadDateOnly(body, "posting_date"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the options of a settlement.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<SettleOrderCommand> SettleAsync(Guid orderId, JsonElement body, IValidator<SettleOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SettleOrderCommand
        {
            OrderId = orderId,
            ValuationMethod = reader.ReadString(body, "valuation_method"),
            PostingDate = reader.ReadDateOnly(body, "posting_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new allocation rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<SaveCoProductRuleCommand> RuleAsync(JsonElement body, IValidator<SaveCoProductRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveCoProductRuleCommand
        {
            BomId = reader.ReadGuid(body, "bom_id"),
            ProductItemId = reader.ReadGuid(body, "product_item_id"),
            ProductType = reader.ReadString(body, "product_type"),
            AllocationMethod = reader.ReadString(body, "allocation_method"),
            OutputRatioQty = reader.ReadDecimal(body, "output_ratio_qty"),
            UnitSalesPrice = reader.ReadDecimal(body, "unit_sales_price"),
            FurtherProcessingCostUnit = reader.ReadDecimal(body, "further_processing_cost_unit"),
            SellingCostUnit = reader.ReadDecimal(body, "selling_cost_unit"),
            PhysicalBasisUnit = reader.ReadDecimal(body, "physical_basis_unit"),
            FixedPercentage = reader.ReadDecimal(body, "fixed_percentage"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an allocation rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateCoProductRuleCommand> RuleChangeAsync(Guid id, JsonElement body, IValidator<UpdateCoProductRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateCoProductRuleCommand
        {
            Id = id,
            ProductType = reader.ReadString(body, "product_type"),
            AllocationMethod = reader.ReadString(body, "allocation_method"),
            OutputRatioQty = reader.ReadDecimal(body, "output_ratio_qty"),
            UnitSalesPrice = reader.ReadDecimal(body, "unit_sales_price"),
            FurtherProcessingCostUnit = reader.ReadDecimal(body, "further_processing_cost_unit"),
            SellingCostUnit = reader.ReadDecimal(body, "selling_cost_unit"),
            PhysicalBasisUnit = reader.ReadDecimal(body, "physical_basis_unit"),
            FixedPercentage = reader.ReadDecimal(body, "fixed_percentage"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
