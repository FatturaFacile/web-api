// <copyright file="PayrollConstructionController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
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
/// The construction trades part of the payroll module: the planned hours by month, the hours balance of an employee and the report for the
/// joint commission. Reading needs "payroll.read" and changing needs "payroll.write".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/payroll/construction")]
[Produces("application/json")]
public sealed class PayrollConstructionController(ISender mediator, ResourceMessages messages) : PayrollResponseController(messages)
{
    private const string Module = "payroll";

    /// <summary>Saves the hours planned by month for a construction agreement.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("calendar", Name = "payroll.construction.calendar.save")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkCalendarSavedDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveCalendar([FromBody] JsonElement body, [FromServices] IValidator<SaveWorkCalendarCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PayrollAgreementPayload.WorkCalendarAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the hours balance of an employee over an accounting year (agreement_code and accounting_year are required, employee_id is optional).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("hours", Name = "payroll.construction.hours")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ConstructionHoursDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Hours(CancellationToken cancellationToken)
    {
        var query = new GetConstructionHoursQuery(Fields());
        return await LoadedAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Builds the report for the joint commission: the hours balance of the employees paid by the hour.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("joint-commission-report", Name = "payroll.construction.joint-commission-report")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<JointCommissionReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> JointCommissionReport(CancellationToken cancellationToken)
    {
        var query = new GetJointCommissionReportQuery(Fields());
        return await LoadedAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Saves the annual hours model and the minimum wages of a construction agreement from a date; the parameters of the same agreement and date are replaced.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("parameters", Name = "payroll.construction.parameters.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayrollConstructionParameterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreParameters([FromBody] JsonElement body, [FromServices] IValidator<SaveConstructionParametersCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PayrollProfilePayload.ConstructionParametersAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    private ConstructionReportFields Fields()
    {
        var reader = new QueryReader(Request.Query);
        return new ConstructionReportFields(reader.ReadText("agreement_code"), reader.ReadInt("accounting_year"), reader.ReadGuid("employee_id"));
    }
}
