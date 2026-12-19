// <copyright file="LeaveManagementPoliciesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.LeaveManagement;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.LeaveManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The leave entitlement policies, the accrual ledgers and the payroll absence summary.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/leave-management")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LeaveManagementPoliciesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "leave_management";
    private const int ConfigurationPerPage = 200;

    /// <summary>Lists the entitlement policies (country and leave_type narrow the list).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("policies", Name = "leave-management.policies.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LmPolicyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Policies(CancellationToken cancellationToken)
    {
        var query = new ListPoliciesQuery(GridRequestReader.Read(Request.Query, ConfigurationPerPage), Raw("country"), Raw("leave_type"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("lm.message.policies", "Leave entitlement policies", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates an entitlement policy.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("policies", Name = "leave-management.policies.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LmPolicyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StorePolicy([FromBody] JsonElement body, [FromServices] IValidator<SavePolicyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LeaveManagementPayload.PolicyAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lm.message.policy_created", "Leave entitlement policy created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Replaces an entitlement policy.</summary>
    /// <param name="id">The policy.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("policies/{id:guid}", Name = "leave-management.policies.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LmPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdatePolicy(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SavePolicyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LeaveManagementPayload.PolicyAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lm.message.policy_updated", "Leave entitlement policy updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes an entitlement policy.</summary>
    /// <param name="id">The policy.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("policies/{id:guid}", Name = "leave-management.policies.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyPolicy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePolicyCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the accrual ledgers: all of them for a manager (employee_id narrows the list), the own ones for everybody else.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("ledgers", Name = "leave-management.ledgers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LmLedgerDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Ledgers(CancellationToken cancellationToken)
    {
        var year = Raw("fiscal_year");
        var query = new ListLedgersQuery(
            GridRequestReader.Read(Request.Query, ConfigurationPerPage),
            Raw("employee_id"),
            year.Length == 0 ? null : ParseOrZero(year),
            Raw("country"),
            Raw("leave_type"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("lm.message.ledgers", "Leave accrual ledgers", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Accrues the leave of a month for the employees and policies of the company.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("ledgers/calculate-monthly", Name = "leave-management.ledgers.calculate-monthly")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LmAccrualRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CalculateMonthly([FromBody] JsonElement body, [FromServices] IValidator<CalculateMonthlyAccrualsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LeaveManagementPayload.MonthlyAccrualsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lm.message.accruals_calculated", "Monthly accruals calculated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Summarizes the absences of a month by employee for payroll (managers only).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("integrations/payroll-summary", Name = "leave-management.integrations.payroll-summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LmPayrollEmployeeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PayrollSummary(CancellationToken cancellationToken)
    {
        var year = Raw("year");
        var month = Raw("month");
        var query = new GetPayrollSummaryQuery(
            year.Length == 0 ? null : ParseOrZero(year),
            month.Length == 0 ? null : ParseOrZero(month),
            Raw("country"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lm.message.payroll_summary", "Payroll absence summary", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Parses a whole number, 0 when the text is not one (Laravel's integer cast), which the validation refuses.</summary>
    /// <param name="raw">The text.</param>
    /// <returns>The number.</returns>
    private static int ParseOrZero(string raw) =>
        int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : 0;

    /// <summary>Reads a query value as text.</summary>
    /// <param name="key">The name.</param>
    /// <returns>The text, empty when missing.</returns>
    private string Raw(string key) => Request.Query[key].ToString();
}
