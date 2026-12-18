// <copyright file="AttendanceTimesheetPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Attendance;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Attendance;

/// <summary>Reads the bodies of the timesheet, time bank, correction and manual entry endpoints.</summary>
public static class AttendanceTimesheetPayload
{
    /// <summary>Reads the body of a manual time bank posting.</summary>
    /// <param name="employeeId">The person.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AdjustTimeBankCommand> AdjustmentAsync(Guid employeeId, JsonElement body, IValidator<AdjustTimeBankCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AdjustTimeBankCommand
        {
            EmployeeId = employeeId,
            Bucket = reader.ReadString(body, "bucket"),
            Type = reader.ReadString(body, "type"),
            MinutesDelta = reader.ReadInt(body, "minutes_delta"),
            EntryDate = reader.ReadDateOnly(body, "entry_date"),
            Reason = reader.ReadString(body, "reason"),
            Notes = reader.ReadString(body, "notes"),
            ReferenceType = reader.ReadString(body, "reference_type"),
            ReferenceId = reader.ReadGuid(body, "reference_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the optional body of a validation.</summary>
    /// <param name="id">The timesheet.</param>
    /// <param name="body">The optional request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ValidateTimesheetCommand> ValidationAsync(Guid id, JsonElement? body, IValidator<ValidateTimesheetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new ValidateTimesheetCommand { Id = id, Note = reader.ReadString(Object(body), "note") }, validator, cancellationToken);
    }

    /// <summary>Reads the body of a monthly close.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    /// <exception cref="RequestValidationException">An employee id is not a UUID.</exception>
    public static Task<CloseMonthCommand> CloseAsync(JsonElement body, IValidator<CloseMonthCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var sent = reader.ReadStringList(body, "employee_ids");
        Optional<IReadOnlyList<Guid>?> ids = default;
        if (sent.HasValue)
        {
            ids = new Optional<IReadOnlyList<Guid>?>(sent.Value is null ? null : [.. sent.Value.Select((text, index) => ParseGuid(text, string.Create(CultureInfo.InvariantCulture, $"employee_ids.{index}")))]);
        }

        var array = reader.ReadArray(body, "allocations");
        var allocations = new List<AttAllocation>();
        if (array.Value is { } elements)
        {
            for (var index = 0; index < elements.Count; index++)
            {
                var item = elements[index];
                var key = string.Create(CultureInfo.InvariantCulture, $"allocations.{index}");
                allocations.Add(new AttAllocation
                {
                    Index = index,
                    EmployeeId = reader.ReadGuid(item, "employee_id", $"{key}.employee_id"),
                    Mode = reader.ReadString(item, "mode", $"{key}.mode"),
                    ApprovedMinutes = reader.ReadInt(item, "approved_minutes", $"{key}.approved_minutes"),
                });
            }
        }

        var command = new CloseMonthCommand
        {
            Year = reader.ReadInt(body, "year"),
            Month = reader.ReadInt(body, "month"),
            EmployeeIds = ids,
            DefaultMode = reader.ReadString(body, "default_mode"),
            Allocations = allocations,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a correction request.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RequestCorrectionCommand> CorrectionAsync(JsonElement body, IValidator<RequestCorrectionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RequestCorrectionCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            WorkDate = reader.ReadDateOnly(body, "work_date"),
            RequestedEventType = reader.ReadString(body, "requested_event_type"),
            RequestedTimestamp = reader.ReadString(body, "requested_timestamp"),
            RequestedDurationMinutes = reader.ReadInt(body, "requested_duration_minutes"),
            RequestedWorkMode = reader.ReadString(body, "requested_work_mode"),
            ReasonCode = reader.ReadString(body, "reason_code"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a rejection.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectCorrectionCommand> RejectionAsync(Guid id, JsonElement body, IValidator<RejectCorrectionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new RejectCorrectionCommand { Id = id, RejectionReason = reader.ReadString(body, "rejection_reason") }, validator, cancellationToken);
    }

    /// <summary>Reads the body of a manual entry.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="ipAddress">The address of the caller.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordManualEntryCommand> ManualEntryAsync(JsonElement body, string? ipAddress, IValidator<RecordManualEntryCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordManualEntryCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            EventType = reader.ReadString(body, "event_type"),
            OccurredAt = reader.ReadString(body, "occurred_at"),
            WorkMode = reader.ReadString(body, "work_mode"),
            Reason = reader.ReadString(body, "reason"),
            IpAddress = ipAddress,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static JsonElement Object(JsonElement? body) =>
        body is { ValueKind: JsonValueKind.Object } sent ? sent : JsonSerializer.SerializeToElement(new { });

    private static Guid ParseGuid(string raw, string key) =>
        Guid.TryParseExact(raw, "D", out var parsed)
            ? parsed
            : throw new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [key] = [$"The {key.Replace('_', ' ').Replace('.', ' ')} field must be a valid UUID."] });
}
