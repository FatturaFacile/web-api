// <copyright file="InputTaxAdjustmentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.SwissVat.Adjustments;
using FluentValidation;

namespace FatturaFacile.Api.SwissVat;

/// <summary>
/// The body of an input tax adjustment (Laravel "StoreInputTaxAdjustmentRequest" and "UpdateInputTaxAdjustmentRequest"):
/// "adjustment_type", "effective_date", "asset_category", "description", "reference_document", "original_cost_chf",
/// "original_vat_rate", "years_elapsed", "private_or_exempt_ratio", "adjustment_amount_chf" and "notes".
/// </summary>
public sealed class InputTaxAdjustmentPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveInputTaxAdjustmentCommand _command;

    private InputTaxAdjustmentPayload(JsonFieldReader reader, SaveInputTaxAdjustmentCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static InputTaxAdjustmentPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new SaveInputTaxAdjustmentCommand
        {
            AdjustmentType = reader.ReadString(body, "adjustment_type"),
            EffectiveDate = reader.ReadDateOnly(body, "effective_date"),
            AssetCategory = reader.ReadString(body, "asset_category"),
            Description = reader.ReadString(body, "description"),
            ReferenceDocument = reader.ReadString(body, "reference_document"),
            OriginalCostChf = reader.ReadDecimal(body, "original_cost_chf"),
            OriginalVatRate = reader.ReadDecimal(body, "original_vat_rate"),
            YearsElapsed = reader.ReadInt(body, "years_elapsed"),
            PrivateOrExemptRatio = reader.ReadDecimal(body, "private_or_exempt_ratio"),
            AdjustmentAmountChf = reader.ReadDecimal(body, "adjustment_amount_chf"),
            Notes = reader.ReadString(body, "notes"),
        };
        return new InputTaxAdjustmentPayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="id">The adjustment to update, or <see langword="null"/> to create one.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveInputTaxAdjustmentCommand> ToCommandAsync(Guid? id, IValidator<SaveInputTaxAdjustmentCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command with { Id = id }, validator, cancellationToken);
}
