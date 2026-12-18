// <copyright file="HrTimePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the bodies of the working time endpoints.</summary>
public static class HrTimePayload
{
    /// <summary>Reads the body of <see cref="RecordOwnClockEventCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordOwnClockEventCommand> ClockAsync(JsonElement body, IValidator<RecordOwnClockEventCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordOwnClockEventCommand
        {
            EventType = reader.ReadString(body, "event_type"),
            Source = reader.ReadString(body, "source"),
            Note = reader.ReadString(body, "note"),
            WorkLocation = reader.ReadString(body, "work_location"),
            WorkLocationNote = reader.ReadString(body, "work_location_note"),
            GpsLat = reader.ReadDecimal(body, "gps_lat"),
            GpsLng = reader.ReadDecimal(body, "gps_lng"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RecordTimeEventCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordTimeEventCommand> RecordAsync(JsonElement body, IValidator<RecordTimeEventCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordTimeEventCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            EventType = reader.ReadString(body, "event_type"),
            Source = reader.ReadString(body, "source"),
            OccurredAt = reader.ReadString(body, "occurred_at"),
            Note = reader.ReadString(body, "note"),
            WorkLocation = reader.ReadString(body, "work_location"),
            WorkLocationNote = reader.ReadString(body, "work_location_note"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CorrectTimeEventCommand"/>.</summary>
    /// <param name="id">The event.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CorrectTimeEventCommand> CorrectAsync(Guid id, JsonElement body, IValidator<CorrectTimeEventCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CorrectTimeEventCommand
        {
            Id = id,
            OccurredAt = reader.ReadString(body, "occurred_at"),
            EventType = reader.ReadString(body, "event_type"),
            Source = reader.ReadString(body, "source"),
            Note = reader.ReadString(body, "note"),
            WorkLocation = reader.ReadString(body, "work_location"),
            WorkLocationNote = reader.ReadString(body, "work_location_note"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="DeleteTimeEventCommand"/>.</summary>
    /// <param name="id">The event.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DeleteTimeEventCommand> DeleteAsync(Guid id, JsonElement? body, IValidator<DeleteTimeEventCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = body is { ValueKind: JsonValueKind.Object } sent
            ? new DeleteTimeEventCommand { Id = id, Reason = reader.ReadString(sent, "reason") }
            : new DeleteTimeEventCommand { Id = id };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveTimeDailyRecordCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveTimeDailyRecordCommand> DailyRecordAsync(JsonElement body, IValidator<SaveTimeDailyRecordCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveTimeDailyRecordCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            Date = reader.ReadDateOnly(body, "date"),
            WorkedMinutes = reader.ReadInt(body, "worked_minutes"),
            StartTime = reader.ReadString(body, "start_time"),
            EndTime = reader.ReadString(body, "end_time"),
            Note = reader.ReadString(body, "note"),
            WorkLocation = reader.ReadString(body, "work_location"),
            WorkLocationNote = reader.ReadString(body, "work_location_note"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
