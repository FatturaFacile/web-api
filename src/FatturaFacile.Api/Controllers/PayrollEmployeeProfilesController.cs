// <copyright file="PayrollEmployeeProfilesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PayrollManagement;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The payroll profiles of the employees: address, bank account, pay type, contract, insurance rates and tax data. Reading needs
/// "payroll.read" and changing needs "payroll.write". Send an "Idempotency-Key" header to make the retries of a write safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/payroll/employee-profiles")]
[Produces("application/json")]
public sealed class PayrollEmployeeProfilesController(ISender mediator, ResourceMessages messages) : PayrollResponseController(messages)
{
    private const string Module = "payroll";

    /// <summary>Lists the payroll profiles; employee_id narrows the list to one employee.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "payroll.employee-profiles.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PayrollEmployeeProfileDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListEmployeeProfilesQuery(GridRequestReader.Read(Request.Query), query.ReadGuid("employee_id"));
        return await ListedAsync(await mediator.Send(request, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the payroll profile of an employee.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{employeeId:guid}", Name = "payroll.employee-profiles.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PayrollEmployeeProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid employeeId, CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetEmployeeProfileQuery(employeeId), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Saves the payroll profile of an employee; the values that are not sent stay as they are.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{employeeId:guid}", Name = "payroll.employee-profiles.save")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayrollEmployeeProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Save(Guid employeeId, [FromBody] JsonElement body, [FromServices] IValidator<SaveEmployeeProfileCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PayrollProfilePayload.ProfileAsync(employeeId, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }
}
