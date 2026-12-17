// <copyright file="ProjectTimesheetsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ProjectManagement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Weekly project timesheets, their approvals and the billing queue, module "projects".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/projects/timesheets")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProjectTimesheetsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "projects";

    /// <summary>Lists the pickers of the timesheet and expense screens.</summary>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("options", Name = "projects.timesheets.options")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TimesheetOptionsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Options(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTimesheetOptionsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.timesheet_options", "Timesheet options", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows the weekly grid of the caller or of another person.</summary>
    /// <param name="week">The week.</param>
    /// <param name="employeeId">The employeeId.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("matrix", Name = "projects.timesheets.matrix.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MatrixDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MatrixShow([FromQuery] string? week, [FromQuery(Name = "employee_id")] Guid? employeeId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTimesheetMatrixQuery { Week = week, EmployeeId = employeeId }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.timesheet", "Weekly timesheet", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves the whole grid of the week of the caller.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPut("matrix", Name = "projects.timesheets.matrix.save")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MatrixDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MatrixSave([FromBody] JsonElement body, [FromServices] IValidator<SaveMatrixCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectTimesheetPayload.MatrixAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.timesheet_saved", "Timesheet saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Clones the rows of the previous week.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("matrix/copy-previous", Name = "projects.timesheets.matrix.copy-previous")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MatrixDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MatrixCopyPrevious([FromBody] JsonElement body, [FromServices] IValidator<CopyPreviousWeekCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectTimesheetPayload.CopyAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.timesheet_copied", "Previous week copied", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Sends the week of the caller for approval.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("periods/submit", Name = "projects.timesheets.periods.submit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TimesheetPeriodDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PeriodsSubmit([FromBody] JsonElement body, [FromServices] IValidator<SubmitWeekCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectTimesheetPayload.SubmitAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.timesheet_submitted", "Timesheet submitted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Approves several weeks as line manager.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("periods/approve", Name = "projects.timesheets.periods.approve-bulk")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ApprovedCountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PeriodsApproveBulk([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ApprovePeriodsCommand { PeriodIds = ProjectTimesheetPayload.Ids(body, "period_ids") }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.timesheets_approved", "Timesheets approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Approves one week as line manager.</summary>
    /// <param name="periodId">The periodId.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("periods/{periodId:guid}/approve", Name = "projects.timesheets.periods.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TimesheetPeriodDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> PeriodsApprove(Guid periodId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ApprovePeriodCommand { PeriodId = periodId }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.timesheets_approved", "Timesheets approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Sends one week back to the employee.</summary>
    /// <param name="periodId">The periodId.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("periods/{periodId:guid}/reject", Name = "projects.timesheets.periods.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TimesheetPeriodDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PeriodsReject(Guid periodId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RejectPeriodCommand { PeriodId = periodId, Reason = ProjectCostingPayload.RejectionReason(body) }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.timesheet_rejected", "Timesheet rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Locks an approved week.</summary>
    /// <param name="periodId">The periodId.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("periods/{periodId:guid}/lock", Name = "projects.timesheets.periods.lock")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TimesheetPeriodDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> PeriodsLock(Guid periodId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new LockPeriodCommand { PeriodId = periodId }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.timesheet_locked", "Timesheet locked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Approves several entries as project manager.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("entries/pm-approve", Name = "projects.timesheets.entries.pm-approve-bulk")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ApprovedCountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> EntriesPmApproveBulk([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ApproveEntriesCommand { EntryIds = ProjectTimesheetPayload.Ids(body, "entry_ids") }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.timesheet_entries_approved", "Entries approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Approves one entry as project manager.</summary>
    /// <param name="entryId">The entryId.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("entries/{entryId:guid}/pm-approve", Name = "projects.timesheets.entries.pm-approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ApprovedCountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> EntriesPmApprove(Guid entryId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ApproveEntriesCommand { EntryIds = [entryId], ByRoute = true }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.timesheet_entries_approved", "Entries approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Rejects an entry; the whole week goes back to the employee.</summary>
    /// <param name="entryId">The entryId.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("entries/{entryId:guid}/pm-reject", Name = "projects.timesheets.entries.pm-reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TimesheetPeriodDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> EntriesPmReject(Guid entryId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RejectEntryCommand { EntryId = entryId, Reason = ProjectCostingPayload.RejectionReason(body) }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.timesheet_rejected", "Timesheet rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Compares the attendance with the project hours.</summary>
    /// <param name="from">The from.</param>
    /// <param name="to">The to.</param>
    /// <param name="employeeId">The employeeId.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("reconciliation", Name = "projects.timesheets.reconciliation")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ReconciliationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reconciliation([FromQuery] string? from, [FromQuery] string? to, [FromQuery(Name = "employee_id")] Guid? employeeId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetReconciliationQuery { From = from, To = to, EmployeeId = employeeId }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.timesheet_reconciliation", "Reconciliation", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the approved billable hours waiting for invoicing.</summary>
    /// <param name="projectId">The projectId.</param>
    /// <param name="upTo">The upTo.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("unbilled", Name = "projects.timesheets.unbilled")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<UnbilledDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Unbilled([FromQuery(Name = "project_id")] Guid? projectId, [FromQuery(Name = "up_to")] string? upTo, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetUnbilledHoursQuery { ProjectId = projectId, UpTo = upTo }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.timesheet_unbilled", "Unbilled hours", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists what waits for the decision of the caller.</summary>
    /// <param name="scope">The scope.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("approvals/inbox", Name = "projects.timesheets.approvals.inbox")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ApprovalInboxDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ApprovalsInbox([FromQuery] string? scope, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetApprovalInboxQuery { Scope = scope }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.timesheet_inbox", "Approvals", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
