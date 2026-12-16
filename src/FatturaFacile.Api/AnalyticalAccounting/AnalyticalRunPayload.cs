// <copyright file="AnalyticalRunPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AnalyticalAccounting.Reports;
using FatturaFacile.Application.AnalyticalAccounting.Runs;
using FluentValidation;

namespace FatturaFacile.Api.AnalyticalAccounting;

/// <summary>Reads the JSON bodies and the query strings of the apportionment runs and of the reports.</summary>
public static class AnalyticalRunPayload
{
    /// <summary>Reads the start of a preview.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<PreviewRunCommand> PreviewAsync(JsonElement body, IValidator<PreviewRunCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PreviewRunCommand
        {
            ScheduleId = reader.ReadGuid(body, "schedule_id"),
            PeriodKey = reader.ReadString(body, "period_key"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the reversal of a run; the body is optional.</summary>
    /// <param name="id">The run.</param>
    /// <param name="request">The request.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ReverseRunCommand> ReverseAsync(Guid id, HttpRequest request, IValidator<ReverseRunCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ReverseCoreAsync(id, request, validator, cancellationToken);
    }

    /// <summary>Reads the filters of the list of runs from the query string.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters; an absent or blank filter is null, an identifier that is not a UUID matches nothing.</returns>
    public static RunFilter Filter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var schedule = AnalyticalPayload.Value(query, "apportionment_schedule_id");
        Guid? scheduleId = null;
        if (schedule is not null)
        {
            scheduleId = Guid.TryParse(schedule, CultureInfo.InvariantCulture, out var id) ? id : Guid.Empty;
        }

        return new RunFilter(AnalyticalPayload.Value(query, "status"), AnalyticalPayload.Value(query, "period_key"), scheduleId);
    }

    /// <summary>Reads the filters of the two reports from the query string.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters as they were sent; the validator checks them.</returns>
    public static ReportFilter Report(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ReportFilter(
            AnalyticalPayload.Value(query, "from"),
            AnalyticalPayload.Value(query, "to"),
            AnalyticalPayload.Value(query, "cost_center_id"),
            AnalyticalPayload.Value(query, "profit_center_id"),
            AnalyticalPayload.Value(query, "center_id"),
            AnalyticalPayload.Value(query, "project_id"),
            AnalyticalPayload.Value(query, "product_line_id"),
            AnalyticalPayload.Value(query, "include_descendants"),
            AnalyticalPayload.Value(query, "group_by"),
            AnalyticalPayload.Value(query, "format"));
    }

    private static async Task<ReverseRunCommand> ReverseCoreAsync(Guid id, HttpRequest request, IValidator<ReverseRunCommand> validator, CancellationToken cancellationToken)
    {
        var body = await AnalyticalPayload.BodyAsync(request, cancellationToken).ConfigureAwait(false);
        var reader = new JsonFieldReader();
        var command = new ReverseRunCommand { Id = id, Reason = reader.ReadString(body, "reason") };
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }
}
