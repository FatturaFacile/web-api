// <copyright file="QualityInspectionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Inspections;
using FluentValidation;

namespace FatturaFacile.Api.Quality;

/// <summary>Reads the inspection bodies.</summary>
public static class QualityInspectionPayload
{
    /// <summary>Reads a manual trigger.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<TriggerInspectionCommand> TriggerAsync(JsonElement body, IValidator<TriggerInspectionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TriggerInspectionCommand
        {
            TriggerStage = reader.ReadString(body, "trigger_stage"),
            ControlPlanId = reader.ReadGuid(body, "control_plan_id"),
            ProductId = reader.ReadGuid(body, "product_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            SourceType = reader.ReadString(body, "source_type"),
            SourceId = reader.ReadGuid(body, "source_id"),
            SourceReference = reader.ReadString(body, "source_reference"),
            LotId = reader.ReadGuid(body, "lot_id"),
            LotCode = reader.ReadString(body, "lot_code"),
            SerialNumber = reader.ReadString(body, "serial_number"),
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            CustomerId = reader.ReadGuid(body, "customer_id"),
            InspectorId = reader.ReadGuid(body, "inspector_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads measurements.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="failureTitle">The title of the non-conformity of a failure.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordMeasurementsCommand> MeasurementsAsync(Guid id, string failureTitle, JsonElement body, IValidator<RecordMeasurementsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var sent = reader.ReadArray(body, "measurements");
        var lines = sent.Value?.Select((entry, index) =>
        {
            var key = "measurements." + index.ToString(CultureInfo.InvariantCulture) + ".";
            return new MeasurementLine
            {
                ParameterId = reader.ReadGuid(entry, "parameter_id", key + "parameter_id"),
                SampleIndex = reader.ReadInt(entry, "sample_index", key + "sample_index"),
                MeasuredValue = reader.ReadDecimal(entry, "measured_value", key + "measured_value"),
                Passed = reader.ReadBoolean(entry, "passed", key + "passed"),
                Note = reader.ReadString(entry, "note", key + "note"),
            };
        }).ToList();
        var command = new RecordMeasurementsCommand
        {
            Id = id,
            FailureTitle = failureTitle,
            Measurements = lines is null ? default : new Optional<IReadOnlyList<MeasurementLine>?>(lines),
            Complete = reader.ReadBoolean(body, "complete"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a concession.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConcedeInspectionCommand> ConcessionAsync(Guid id, JsonElement body, IValidator<ConcedeInspectionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConcedeInspectionCommand { Id = id, ConcessionNotes = reader.ReadString(body, "concession_notes") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
