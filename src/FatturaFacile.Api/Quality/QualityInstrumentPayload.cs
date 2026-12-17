// <copyright file="QualityInstrumentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Quality.Instruments;
using FluentValidation;

namespace FatturaFacile.Api.Quality;

/// <summary>Reads the bodies of the instrument requests.</summary>
public static class QualityInstrumentPayload
{
    /// <summary>Reads the body of a registration.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateInstrumentCommand> CreationAsync(JsonElement body, IValidator<CreateInstrumentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateInstrumentCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            SerialNumber = reader.ReadString(body, "serial_number"),
            Manufacturer = reader.ReadString(body, "manufacturer"),
            Location = reader.ReadString(body, "location"),
            Unit = reader.ReadString(body, "unit"),
            RangeMin = reader.ReadDecimal(body, "range_min"),
            RangeMax = reader.ReadDecimal(body, "range_max"),
            Tolerance = reader.ReadDecimal(body, "tolerance"),
            CalibrationIntervalDays = reader.ReadInt(body, "calibration_interval_days"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a change.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateInstrumentCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateInstrumentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateInstrumentCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            SerialNumber = reader.ReadString(body, "serial_number"),
            Manufacturer = reader.ReadString(body, "manufacturer"),
            Location = reader.ReadString(body, "location"),
            Unit = reader.ReadString(body, "unit"),
            RangeMin = reader.ReadDecimal(body, "range_min"),
            RangeMax = reader.ReadDecimal(body, "range_max"),
            Tolerance = reader.ReadDecimal(body, "tolerance"),
            CalibrationIntervalDays = reader.ReadInt(body, "calibration_interval_days"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a calibration.</summary>
    /// <param name="id">The instrument.</param>
    /// <param name="title">The title of an out of tolerance non-conformity.</param>
    /// <param name="description">Its description.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordCalibrationCommand> CalibrationAsync(Guid id, string title, string description, JsonElement body, IValidator<RecordCalibrationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordCalibrationCommand(id, title, description)
        {
            CalibratedOn = reader.ReadDateOnly(body, "calibrated_on"),
            NextDueOn = reader.ReadDateOnly(body, "next_due_on"),
            Result = reader.ReadString(body, "result"),
            AsFoundError = reader.ReadDecimal(body, "as_found_error"),
            AsLeftError = reader.ReadDecimal(body, "as_left_error"),
            Laboratory = reader.ReadString(body, "laboratory"),
            CertificateNumber = reader.ReadString(body, "certificate_number"),
            CertificateDocumentId = reader.ReadGuid(body, "certificate_document_id"),
            ExpandedUncertainty = reader.ReadDecimal(body, "expanded_uncertainty"),
            CoverageFactor = reader.ReadDecimal(body, "coverage_factor"),
            ReferenceStandard = reader.ReadString(body, "reference_standard"),
            TraceabilityReference = reader.ReadString(body, "traceability_reference"),
            DecisionRule = reader.ReadString(body, "decision_rule"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
