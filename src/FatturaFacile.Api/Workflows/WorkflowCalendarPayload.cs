// <copyright file="WorkflowCalendarPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Workflows.Calendars;
using FatturaFacile.Application.Workflows.Remote;
using FluentValidation;

namespace FatturaFacile.Api.Workflows;

/// <summary>Reads the bodies of the calendar and remote approval routes.</summary>
public static class WorkflowCalendarPayload
{
    /// <summary>A new calendar.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWorkflowCalendarCommand> ReadNewAsync(
        JsonElement body,
        IValidator<CreateWorkflowCalendarCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateWorkflowCalendarCommand(Fields(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>A changed calendar.</summary>
    /// <param name="id">The calendar.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateWorkflowCalendarCommand> ReadChangeAsync(
        Guid id,
        JsonElement body,
        IValidator<UpdateWorkflowCalendarCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateWorkflowCalendarCommand(id, Fields(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>A holiday.</summary>
    /// <param name="calendarId">The calendar.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWorkflowHolidayCommand> ReadHolidayAsync(
        Guid calendarId,
        JsonElement body,
        IValidator<CreateWorkflowHolidayCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateWorkflowHolidayCommand
        {
            CalendarId = calendarId,
            HolidayDate = reader.ReadDateOnly(body, "holiday_date"),
            Name = reader.ReadString(body, "name"),
            HolidayType = reader.ReadString(body, "holiday_type"),
            Region = reader.ReadString(body, "region"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>A request to seed public holidays.</summary>
    /// <param name="calendarId">The calendar.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SeedWorkflowHolidaysCommand> ReadSeedAsync(
        Guid calendarId,
        JsonElement body,
        IValidator<SeedWorkflowHolidaysCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SeedWorkflowHolidaysCommand
        {
            CalendarId = calendarId,
            Country = reader.ReadString(body, "country"),
            Year = reader.ReadInt(body, "year"),
            Canton = reader.ReadString(body, "canton"),
            PatronSaint = reader.ReadString(body, "patron_saint"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>A confirmation of a remote approval.</summary>
    /// <param name="token">The secret of the path, or null to read it from the body.</param>
    /// <param name="body">The body.</param>
    /// <param name="request">The HTTP request.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConfirmWorkflowRemoteApprovalCommand> ReadConfirmationAsync(
        string? token,
        JsonElement body,
        HttpRequest request,
        IValidator<ConfirmWorkflowRemoteApprovalCommand> validator,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var reader = new JsonFieldReader();
        var command = new ConfirmWorkflowRemoteApprovalCommand
        {
            Token = token ?? reader.ReadString(body, "token").Value,
            TokenInBody = token is null,
            Action = reader.ReadString(body, "action"),
            Confirm = reader.ReadBoolean(body, "confirm"),
            Comment = reader.ReadString(body, "comment"),
            Password = reader.ReadString(body, "password"),
            Otp = reader.ReadString(body, "otp"),
            IpAddress = request.HttpContext.Connection.RemoteIpAddress?.ToString(),
            UserAgent = request.Headers.UserAgent.ToString(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static WorkflowCalendarFields Fields(JsonFieldReader reader, JsonElement body) => new()
    {
        Name = reader.ReadString(body, "name"),
        Timezone = reader.ReadString(body, "timezone"),
        WorkMonday = reader.ReadBoolean(body, "work_monday"),
        WorkTuesday = reader.ReadBoolean(body, "work_tuesday"),
        WorkWednesday = reader.ReadBoolean(body, "work_wednesday"),
        WorkThursday = reader.ReadBoolean(body, "work_thursday"),
        WorkFriday = reader.ReadBoolean(body, "work_friday"),
        WorkSaturday = reader.ReadBoolean(body, "work_saturday"),
        WorkSunday = reader.ReadBoolean(body, "work_sunday"),
        WorkHoursStart = reader.ReadString(body, "work_hours_start"),
        WorkHoursEnd = reader.ReadString(body, "work_hours_end"),
        IsDefault = reader.ReadBoolean(body, "is_default"),
    };
}
