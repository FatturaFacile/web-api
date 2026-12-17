// <copyright file="QmcInspectionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.QualityMaintenance.Inspections;
using FluentValidation;

namespace FatturaFacile.Api.QualityMaintenance;

/// <summary>Reads the bodies of the inspection requests.</summary>
public static class QmcInspectionPayload
{
    /// <summary>Reads the body of a new inspection.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<StartInspectionCommand> StartAsync(JsonElement body, IValidator<StartInspectionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new StartInspectionCommand
        {
            PlanId = reader.ReadGuid(body, "plan_id"),
            LotNumber = reader.ReadString(body, "lot_number"),
            SerialNumber = reader.ReadString(body, "serial_number"),
            ReferenceType = reader.ReadString(body, "reference_type"),
            ReferenceId = reader.ReadString(body, "reference_id"),
            ReferenceLabel = reader.ReadString(body, "reference_label"),
            InspectorId = reader.ReadGuid(body, "inspector_id"),
            QuantityInspected = reader.ReadDecimal(body, "quantity_inspected"),
            AutoNcr = reader.ReadBoolean(body, "auto_ncr"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the results.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordInspectionResultsCommand> ResultsAsync(Guid id, JsonElement body, IValidator<RecordInspectionResultsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var array = reader.ReadArray(body, "results");
        var command = new RecordInspectionResultsCommand
        {
            Id = id,
            InstrumentId = reader.ReadGuid(body, "instrument_id"),
            Results = array.HasValue
                ? new Optional<IReadOnlyList<InspectionResultInput>?>(array.Value?.Select((row, index) => Result(reader, row, index)).ToList())
                : default,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a completion.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CompleteInspectionCommand> CompletionAsync(Guid id, JsonElement body, IValidator<CompleteInspectionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CompleteInspectionCommand
        {
            Id = id,
            AutoNcr = reader.ReadBoolean(body, "auto_ncr"),
            OverrideStatus = reader.ReadString(body, "override_status"),
            DispositionNotes = reader.ReadString(body, "disposition_notes"),
            QuantityInspected = reader.ReadDecimal(body, "quantity_inspected"),
            QuantityRejected = reader.ReadDecimal(body, "quantity_rejected"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static InspectionResultInput Result(JsonFieldReader reader, JsonElement row, int index)
    {
        if (row.ValueKind != JsonValueKind.Object)
        {
            return new InspectionResultInput();
        }

        string Key(string name) => "results." + index.ToString(CultureInfo.InvariantCulture) + "." + name;
        return new InspectionResultInput
        {
            CharacteristicCode = reader.ReadString(row, "characteristic_code", Key("characteristic_code")).Value,
            MeasuredValue = reader.ReadDecimal(row, "measured_value", Key("measured_value")).Value,
            DefectCount = reader.ReadInt(row, "defect_count", Key("defect_count")).Value,
            QualitativeResult = reader.ReadString(row, "qualitative_result", Key("qualitative_result")).Value,
            InstrumentId = reader.ReadGuid(row, "instrument_id", Key("instrument_id")).Value,
            MeasuredAt = reader.ReadDate(row, "measured_at", Key("measured_at")).Value,
            Notes = reader.ReadString(row, "notes", Key("notes")).Value,
        };
    }
}
