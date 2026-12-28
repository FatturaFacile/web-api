// <copyright file="BeekeepingRegisterPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Api.Beekeeping;

/// <summary>
/// Parses the JSON bodies of the varroa register, movement and tax routes into validated commands.
/// </summary>
public static class BeekeepingRegisterPayload
{
    /// <summary>Reads <see cref="RegisterVarroaTreatmentCommand"/> from JSON.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RegisterVarroaTreatmentCommand> TreatmentAsync(JsonElement body, IValidator<RegisterVarroaTreatmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RegisterVarroaTreatmentCommand(
            reader.ReadGuid(body, "apiary_id").Value,
            reader.ReadBoolean(body, "whole_apiary").Value,
            reader.ReadNullableGuidList(body, "hive_ids").Value,
            reader.ReadDateOnly(body, "treatment_date").Value,
            reader.ReadDateOnly(body, "treatment_end_date").Value,
            reader.ReadString(body, "product").Value,
            reader.ReadString(body, "active_substance").Value,
            reader.ReadString(body, "commercial_name").Value,
            reader.ReadString(body, "drug_batch").Value,
            reader.ReadString(body, "prescription_ref").Value,
            reader.ReadString(body, "veterinarian").Value,
            reader.ReadString(body, "dosage").Value,
            reader.ReadString(body, "application_method").Value,
            reader.ReadInt(body, "withdrawal_days").Value,
            reader.ReadString(body, "notes").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="RecordVarroaCountCommand"/> from JSON.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordVarroaCountCommand> CountAsync(JsonElement body, IValidator<RecordVarroaCountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordVarroaCountCommand(
            reader.ReadGuid(body, "hive_id").Value,
            reader.ReadGuid(body, "treatment_id").Value,
            reader.ReadDateOnly(body, "counted_on").Value,
            reader.ReadString(body, "count_type").Value,
            reader.ReadDecimal(body, "mites_per_day").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="PlanMovementCommand"/> from JSON.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PlanMovementCommand> MovementAsync(JsonElement body, IValidator<PlanMovementCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PlanMovementCommand(
            reader.ReadString(body, "kind").Value,
            reader.ReadGuid(body, "origin_apiary_id").Value,
            reader.ReadGuid(body, "destination_apiary_id").Value,
            reader.ReadString(body, "destination_label").Value,
            reader.ReadString(body, "destination_registry_code").Value,
            reader.ReadString(body, "counterpart").Value,
            reader.ReadString(body, "target_flora").Value,
            reader.ReadString(body, "subject").Value,
            reader.ReadInt(body, "quantity").Value,
            reader.ReadString(body, "vehicle_plate").Value,
            reader.ReadDateOnly(body, "departure_date").Value,
            reader.ReadDateOnly(body, "return_date").Value,
            reader.ReadString(body, "notes").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="ChangeMovementStatusCommand"/> from JSON.</summary>
    /// <param name="id">The movement.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ChangeMovementStatusCommand> StatusAsync(Guid id, JsonElement body, IValidator<ChangeMovementStatusCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ChangeMovementStatusCommand(id, reader.ReadString(body, "status").Value, reader.ReadDateOnly(body, "arrival_date").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="SaveTaxProfileCommand"/> from JSON.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveTaxProfileCommand> TaxProfileAsync(JsonElement body, IValidator<SaveTaxProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveTaxProfileCommand(
            reader.ReadString(body, "country").Value,
            reader.ReadString(body, "regime").Value,
            reader.ReadDecimal(body, "annual_turnover").Value,
            reader.ReadDecimalMap(body, "compensation_overrides").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="QuoteTaxQuery"/> from JSON.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<QuoteTaxQuery> QuoteAsync(JsonElement body, IValidator<QuoteTaxQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new QuoteTaxQuery(
            reader.ReadString(body, "country").Value,
            reader.ReadString(body, "product_kind").Value,
            reader.ReadString(body, "sale_channel").Value,
            reader.ReadDecimal(body, "net_amount").Value);
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }
}
