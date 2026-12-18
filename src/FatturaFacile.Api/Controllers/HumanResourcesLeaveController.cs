// <copyright file="HumanResourcesLeaveController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.HumanResources;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.Leave;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Leave types, accrual policies, balances, calendar and requests.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hr")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class HumanResourcesLeaveController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";
    private const int ConfigurationPerPage = 200;

    /// <summary>Lists the leave types by code.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("leave-types", Name = "hr.leave-types.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LeaveTypeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Types(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListLeaveTypesQuery(GridRequestReader.Read(Request.Query, ConfigurationPerPage)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.leave_types", "Leave types", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a leave type.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("leave-types", Name = "hr.leave-types.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LeaveTypeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreType([FromBody] JsonElement body, [FromServices] IValidator<CreateLeaveTypeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrLeavePayload.TypeAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.leave_type_saved", "Leave type saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes a leave type.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("leave-types/{id:guid}", Name = "hr.leave-types.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LeaveTypeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateType(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateLeaveTypeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrLeavePayload.TypeChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.leave_type_saved", "Leave type saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the accrual policies by code.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("leave-accrual-policies", Name = "hr.leave-accrual-policies.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LeaveAccrualPolicyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Policies(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListLeaveAccrualPoliciesQuery(GridRequestReader.Read(Request.Query, ConfigurationPerPage)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.leave_policies", "Accrual policies", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates an accrual policy.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("leave-accrual-policies", Name = "hr.leave-accrual-policies.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LeaveAccrualPolicyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StorePolicy([FromBody] JsonElement body, [FromServices] IValidator<CreateLeaveAccrualPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrLeavePayload.PolicyAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.leave_policy_saved", "Accrual policy saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes an accrual policy.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("leave-accrual-policies/{id:guid}", Name = "hr.leave-accrual-policies.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LeaveAccrualPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdatePolicy(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateLeaveAccrualPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrLeavePayload.PolicyChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.leave_policy_saved", "Accrual policy saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes an accrual policy.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("leave-accrual-policies/{id:guid}", Name = "hr.leave-accrual-policies.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyPolicy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteLeaveAccrualPolicyCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the leave balances, latest year first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("leave-balances", Name = "hr.leave-balances.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LeaveBalanceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Balances(CancellationToken cancellationToken)
    {
        var employee = QueryGuid("employee_id");
        var result = await mediator.Send(new ListLeaveBalancesQuery(GridRequestReader.Read(Request.Query), employee), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.leave_balances", "Leave balances", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Accrues the balances of a year for one month.</summary>
    /// <param name="body">The optional year and month.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("leave-balances/accrue", Name = "hr.leave-balances.accrue")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LeaveAccrualsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Accrue([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RunLeaveAccrualsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrLeavePayload.AccrualsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.leave_accrued", "Leave accrued", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists pending and approved absences of a period.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("leave-calendar", Name = "hr.leave-calendar")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LeaveCalendarEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Calendar(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLeaveCalendarQuery(QueryDate("from"), QueryDate("to"), QueryGuid("department_id")), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.leave_calendar", "Leave calendar", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the leave requests, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("leave-requests", Name = "hr.leave-requests.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LeaveRequestDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Requests(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListLeaveRequestsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.leave_requests", "Leave requests", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Submits a leave request.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("leave-requests", Name = "hr.leave-requests.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LeaveRequestDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Submit([FromBody] JsonElement body, [FromServices] IValidator<SubmitLeaveRequestCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrLeavePayload.SubmitAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.leave_submitted", "Leave request submitted", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Approves a pending request.</summary>
    /// <param name="id">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("leave-requests/{id:guid}/approve", Name = "hr.leave-requests.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LeaveRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ApproveLeaveRequestCommand(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.leave_approved", "Leave request approved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Rejects a pending request.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The optional reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("leave-requests/{id:guid}/reject", Name = "hr.leave-requests.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LeaveRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RejectLeaveRequestCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrLeavePayload.RejectAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.leave_rejected", "Leave request rejected", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Cancels a pending request, or an approved one that has not started.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("leave-requests/{id:guid}/cancel", Name = "hr.leave-requests.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LeaveRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CancelLeaveRequestCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrLeavePayload.CancelAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.leave_cancelled", "Leave request cancelled", cancellationToken).ConfigureAwait(false);
    }

    private Guid? QueryGuid(string key)
    {
        var raw = Request.Query[key].ToString();

        if (raw.Length == 0)
        {
            return null;
        }

        // An identifier that cannot be parsed matches nothing.
        return Guid.TryParse(raw, out var parsed) ? parsed : Guid.Empty;
    }

    private DateOnly? QueryDate(string key) =>
        DateOnly.TryParseExact(Request.Query[key].ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;

    private async Task<IActionResult> ListedAsync<T>(GridResult<T> result, string key, string fallback, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private async Task<IActionResult> SucceededAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> CreatedAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
