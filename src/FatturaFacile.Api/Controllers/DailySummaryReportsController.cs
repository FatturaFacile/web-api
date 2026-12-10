// <copyright file="DailySummaryReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Reports.DailySummary;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The ERP daily summary report of the signed-in user (Laravel "DailySummaryReportController"): live preview, on-demand and
/// test dispatch, and the delivery history with the audit trail. Every authenticated user of the company may use it.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/reports/daily-summary")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class DailySummaryReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Renders the live HTML, text and structured summary; "language" and the "include_dashboard", "include_billing",
    /// "include_deadlines", "include_crm", "include_calendar", "include_inventory", "include_support", "include_news" and
    /// "include_insights" flags that are not sent come from the stored preference.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview.</returns>
    [HttpGet("preview", Name = "reports.daily-summary.preview")]
    [ProducesResponseType<ApiResponse<DailySummaryPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(CancellationToken cancellationToken)
    {
        var preview = await mediator.Send(ReadPreviewQuery(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("reports.messages.preview_generated", "Daily summary report preview generated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>
    /// Queues the report for the signed-in user, or for another member of the company when the caller owns or administers it.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The optional "user_id" of the member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The queued report.</returns>
    [HttpPost("send-now", Name = "reports.daily-summary.send-now")]
    [ProducesResponseType<ApiResponse<ReportQueuedDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SendNow([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SendDailySummaryNowCommand? body, CancellationToken cancellationToken)
    {
        var queued = await mediator.Send(body ?? new SendDailySummaryNowCommand(UserId: null), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("reports.messages.queued", "Daily summary report queued", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(queued, message));
    }

    /// <summary>Queues a test report for the signed-in user; at most five test reports every five minutes.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The queued report.</returns>
    [HttpPost("send-test", Name = "reports.daily-summary.send-test")]
    [ProducesResponseType<ApiResponse<ReportQueuedDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> SendTest(CancellationToken cancellationToken)
    {
        var queued = await mediator.Send(new SendDailySummaryTestCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("reports.messages.test_queued", "Test daily summary report queued", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(queued, message));
    }

    /// <summary>Lists the delivery history and the audit trail: all of the company for an owner or administrator, the own ones for everybody else.</summary>
    /// <param name="deliveriesPage">The page of deliveries (15 per page).</param>
    /// <param name="auditPage">The page of audit entries (20 per page).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deliveries and the audit entries, with their totals in the metadata.</returns>
    [HttpGet("audit-logs", Name = "reports.daily-summary.audit-logs")]
    [ProducesResponseType<ApiResponse<ReportAuditLogsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AuditLogs(
        [FromQuery(Name = "deliveries_page")] int deliveriesPage = 1,
        [FromQuery(Name = "audit_page")] int auditPage = 1,
        CancellationToken cancellationToken = default)
    {
        var logs = await mediator.Send(new ListReportAuditLogsQuery(deliveriesPage, auditPage), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("reports.messages.audit_logs_retrieved", "Scheduled report delivery and audit logs retrieved", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["deliveries_total"] = logs.DeliveriesTotal, ["audit_total"] = logs.AuditTotal };
        return Ok(ApiResponse.Success(logs, message, meta));
    }

    private static PreviewDailySummaryQuery ReadPreviewQuery(IQueryCollection query)
    {
        var language = query["language"].ToString();
        return new PreviewDailySummaryQuery
        {
            Language = string.IsNullOrWhiteSpace(language) ? null : language.Trim(),
            IncludeDashboard = Flag(query, "include_dashboard"),
            IncludeBilling = Flag(query, "include_billing"),
            IncludeDeadlines = Flag(query, "include_deadlines"),
            IncludeCrm = Flag(query, "include_crm"),
            IncludeCalendar = Flag(query, "include_calendar"),
            IncludeInventory = Flag(query, "include_inventory"),
            IncludeSupport = Flag(query, "include_support"),
            IncludeNews = Flag(query, "include_news"),
            IncludeInsights = Flag(query, "include_insights"),
        };
    }

    private static bool? Flag(IQueryCollection query, string name) =>
        query.TryGetValue(name, out var value) ? QueryFlags.Parse(value.ToString()) : null;
}
