// <copyright file="SwissVatTaxCodePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.SwissVat.Setup;
using FluentValidation;

namespace FatturaFacile.Api.SwissVat;

/// <summary>
/// The body of a Swiss VAT tax code (Laravel "StoreSwissVatTaxCodeRequest" and "UpdateSwissVatTaxCodeRequest"): "code", "name",
/// "description", "rate_type", "exemption_type", "rate_percent", "afc_box", "is_bezugsteuer", "is_input_tax_deductible",
/// "sss_sector_code", "effective_from", "effective_to" and "is_active".
/// </summary>
public sealed class SwissVatTaxCodePayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveSwissVatTaxCodeCommand _command;

    private SwissVatTaxCodePayload(JsonFieldReader reader, SaveSwissVatTaxCodeCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static SwissVatTaxCodePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new SaveSwissVatTaxCodeCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            RateType = reader.ReadString(body, "rate_type"),
            ExemptionType = reader.ReadString(body, "exemption_type"),
            RatePercent = reader.ReadDecimal(body, "rate_percent"),
            AfcBox = reader.ReadString(body, "afc_box"),
            IsBezugsteuer = reader.ReadBoolean(body, "is_bezugsteuer"),
            IsInputTaxDeductible = reader.ReadBoolean(body, "is_input_tax_deductible"),
            SssSectorCode = reader.ReadString(body, "sss_sector_code"),
            EffectiveFrom = reader.ReadDateOnly(body, "effective_from"),
            EffectiveTo = reader.ReadDateOnly(body, "effective_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return new SwissVatTaxCodePayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="id">The tax code to update, or <see langword="null"/> to create one.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveSwissVatTaxCodeCommand> ToCommandAsync(Guid? id, IValidator<SaveSwissVatTaxCodeCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command with { Id = id }, validator, cancellationToken);
}
