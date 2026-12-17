// <copyright file="BomEngineeringPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProductionMasterData.BomEngineering;
using FatturaFacile.Application.ProductionMasterData.EngineeringChanges;
using FluentValidation;

namespace FatturaFacile.Api.ProductionMasterData;

/// <summary>Reads the bodies of BOM engineering and engineering change requests.</summary>
public static class BomEngineeringPayload
{
    /// <summary>Reads a draft or revision request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReviseBomWithChangeCommand> RevisionAsync(JsonElement body, IValidator<ReviseBomWithChangeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReviseBomWithChangeCommand
        {
            SourceBomId = reader.ReadGuid(body, "source_bom_id"),
            Title = reader.ReadString(body, "title"),
            Reason = reader.ReadString(body, "reason"),
            NewRevision = reader.ReadString(body, "new_revision"),
            MfgItemId = reader.ReadGuid(body, "mfg_item_id"),
            Name = reader.ReadString(body, "name"),
            BomNumber = reader.ReadString(body, "bom_number"),
            Revision = reader.ReadString(body, "revision"),
            BomType = reader.ReadString(body, "bom_type"),
            BaseQuantity = reader.ReadDecimal(body, "base_quantity"),
            Uom = reader.ReadString(body, "uom"),
            EffectiveFrom = reader.ReadDateOnly(body, "effective_from"),
            EffectiveTo = reader.ReadDateOnly(body, "effective_to"),
            Notes = reader.ReadString(body, "notes"),
            Components = ProductionMasterDataPayload.Lines(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a mass replacement request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<MassReplaceComponentCommand> ReplacementAsync(JsonElement body, IValidator<MassReplaceComponentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new MassReplaceComponentCommand
        {
            ObsoleteItemId = reader.ReadGuid(body, "obsolete_item_id"),
            SubstituteItemId = reader.ReadGuid(body, "substitute_item_id"),
            Reason = reader.ReadString(body, "reason"),
            EffectiveFrom = reader.ReadDateOnly(body, "effective_from"),
            DryRun = reader.ReadBoolean(body, "dry_run"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an import request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ImportBomCommand> ImportAsync(JsonElement body, IValidator<ImportBomCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var rows = reader.ReadArray(body, "rows");
        var command = new ImportBomCommand
        {
            ProductCode = reader.ReadString(body, "product_code"),
            Name = reader.ReadString(body, "name"),
            DryRun = reader.ReadBoolean(body, "dry_run"),
            Rows = !rows.HasValue ? default : new Optional<IReadOnlyList<BomImportRowInput>?>(Items(rows.Value, (row, index) => Row(reader, row, index))),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a co-product replacement.</summary>
    /// <param name="id">The revision.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReplaceBomCoProductsCommand> CoProductsAsync(Guid id, JsonElement body, IValidator<ReplaceBomCoProductsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var lines = reader.ReadArray(body, "co_products");
        var command = new ReplaceBomCoProductsCommand
        {
            Id = id,
            CoProducts = !lines.HasValue ? default : new Optional<IReadOnlyList<BomCoProductInput>?>(Items(lines.Value, (line, index) => CoProduct(reader, line, index))),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new engineering change.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateEngineeringChangeCommand> ChangeAsync(JsonElement body, IValidator<CreateEngineeringChangeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateEngineeringChangeCommand
        {
            BomId = reader.ReadGuid(body, "bom_id"),
            Title = reader.ReadString(body, "title"),
            Reason = reader.ReadString(body, "reason"),
            Description = reader.ReadString(body, "description"),
            ChangeType = reader.ReadString(body, "change_type"),
            EffectiveDate = reader.ReadDateOnly(body, "effective_date"),
            NewRevision = reader.ReadString(body, "new_revision"),
            Components = ProductionMasterDataPayload.Lines(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a rejection.</summary>
    /// <param name="id">The change.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectEngineeringChangeCommand> RejectionAsync(Guid id, JsonElement body, IValidator<RejectEngineeringChangeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectEngineeringChangeCommand { Id = id, Reason = reader.ReadString(body, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static IReadOnlyList<T>? Items<T>(IReadOnlyList<JsonElement>? elements, Func<JsonElement, int, T> read) =>
        elements is null ? null : [.. elements.Select(read)];

    private static BomImportRowInput Row(JsonFieldReader reader, JsonElement body, int index)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"rows.{index}.");
        return new BomImportRowInput
        {
            ItemCode = reader.ReadString(body, "item_code", prefix + "item_code"),
            QuantityPer = reader.ReadString(body, "quantity_per", prefix + "quantity_per"),
            Uom = reader.ReadString(body, "uom", prefix + "uom"),
            ScrapPercentage = reader.ReadDecimal(body, "scrap_percentage", prefix + "scrap_percentage"),
            YieldPercentage = reader.ReadDecimal(body, "yield_percentage", prefix + "yield_percentage"),
            FixedScrapQuantity = reader.ReadDecimal(body, "fixed_scrap_quantity", prefix + "fixed_scrap_quantity"),
            OperationSequence = reader.ReadInt(body, "operation_sequence", prefix + "operation_sequence"),
            Notes = reader.ReadString(body, "notes", prefix + "notes"),
        };
    }

    private static BomCoProductInput CoProduct(JsonFieldReader reader, JsonElement body, int index)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"co_products.{index}.");
        return new BomCoProductInput
        {
            ProductItemId = reader.ReadGuid(body, "product_item_id", prefix + "product_item_id"),
            ProductType = reader.ReadString(body, "product_type", prefix + "product_type"),
            OutputRatioQty = reader.ReadDecimal(body, "output_ratio_qty", prefix + "output_ratio_qty"),
            CostAllocationPercentage = reader.ReadDecimal(body, "cost_allocation_percentage", prefix + "cost_allocation_percentage"),
        };
    }
}
