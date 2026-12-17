// <copyright file="ProjectTimesheetPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FluentValidation;

namespace FatturaFacile.Api.ProjectManagement;

/// <summary>Reads the requests about timesheets.</summary>
public static class ProjectTimesheetPayload
{
    /// <summary>Reads the weekly grid.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveMatrixCommand> MatrixAsync(JsonElement body, IValidator<SaveMatrixCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var rows = reader.ReadArray(body, "rows");
        var command = new SaveMatrixCommand
        {
            WeekIso = reader.ReadString(body, "week_iso"),
            HasRows = new Optional<bool?>(rows.Value is not null),
            Rows = [.. rows.Value?.Select((row, index) => ReadRow(reader, row, string.Create(CultureInfo.InvariantCulture, $"rows.{index}."))) ?? []],
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the copy of the previous week.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CopyPreviousWeekCommand> CopyAsync(JsonElement body, IValidator<CopyPreviousWeekCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CopyPreviousWeekCommand
        {
            WeekIso = reader.ReadString(body, "week_iso"),
            IncludeHours = reader.ReadBoolean(body, "include_hours"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a submission.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SubmitWeekCommand> SubmitAsync(JsonElement body, IValidator<SubmitWeekCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SubmitWeekCommand
        {
            WeekIso = reader.ReadString(body, "week_iso"),
            AcknowledgeDiscrepancy = reader.ReadBoolean(body, "acknowledge_discrepancy"),
            DiscrepancyNote = reader.ReadString(body, "discrepancy_note"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a list of ids; entries that are not ids become empty and fail validation.</summary>
    /// <param name="body">The body.</param>
    /// <param name="name">The property.</param>
    /// <returns>The ids.</returns>
    public static IReadOnlyList<Guid> Ids(JsonElement body, string name)
    {
        var reader = new JsonFieldReader();
        return [.. reader.ReadStringList(body, name).Value?.Select(value => Guid.TryParse(value, out var id) ? id : Guid.Empty).Where(id => id != Guid.Empty) ?? []];
    }

    private static MatrixRowInput ReadRow(JsonFieldReader reader, JsonElement row, string at) => new()
    {
        ProjectId = reader.ReadGuid(row, "project_id", at + "project_id"),
        WbsNodeId = reader.ReadGuid(row, "wbs_node_id", at + "wbs_node_id"),
        TicketId = reader.ReadGuid(row, "ticket_id", at + "ticket_id"),
        ActivityTypeCode = reader.ReadString(row, "activity_type_code", at + "activity_type_code"),
        IsBillable = reader.ReadBoolean(row, "is_billable", at + "is_billable"),
        Cells = reader.ReadObject(row, "cells").Value?.Select(cell => ReadCell(reader, cell.Key, cell.Value, at + "cells." + cell.Key + ".")).ToList() ?? [],
    };

    private static MatrixCellInput ReadCell(JsonFieldReader reader, string date, JsonElement cell, string at) => new()
    {
        Date = date,
        Hours = reader.ReadDecimal(cell, "hours", at + "hours"),
        Description = reader.ReadString(cell, "description", at + "description"),
    };
}
