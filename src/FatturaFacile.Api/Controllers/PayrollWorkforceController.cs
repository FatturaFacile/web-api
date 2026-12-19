// <copyright file="PayrollWorkforceController.cs" company="Fattura Facile">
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
/// The compliance data of the payroll: the workers residing in Italy with the nights they spent away from home and the legal parameters
/// by topic and year. Reading needs "payroll.read" and changing needs "payroll.write". Send an "Idempotency-Key" header to make the
/// retries of a write safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/payroll")]
[Produces("application/json")]
public sealed class PayrollWorkforceController(ISender mediator, ResourceMessages messages) : PayrollResponseController(messages)
{
    private const string Module = "payroll";

    /// <summary>Lists the workers residing in Italy with their regime, the nights away from home and the gross salary of the final runs of the year (year is required).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("frontier-workers", Name = "payroll.frontier-workers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FrontierOverviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> FrontierWorkers(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        return await LoadedAsync(await mediator.Send(new GetFrontierOverviewQuery(reader.ReadInt("year"), reader.ReadText("version")), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Saves the nights a worker spent away from home in a year.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("frontier-workers/{employeeId:guid}/nights", Name = "payroll.frontier-workers.nights")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FrontierNightsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Nights(Guid employeeId, [FromBody] JsonElement body, [FromServices] IValidator<SaveFrontierNightsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PayrollWorkforcePayload.NightsAsync(employeeId, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the legal parameters by topic and year, latest year first: the shared rows and the ones of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("legal-parameters", Name = "payroll.legal-parameters.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PayrollLegalParameterDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> LegalParameters(CancellationToken cancellationToken) =>
        await ListedAsync(await mediator.Send(new ListPayrollLegalParametersQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Saves the legal parameters of a topic and year for the company; a shared row of the same topic and year stays as it is.</summary>
    /// <param name="topic">The topic: ahv, alv, bvg, uvg, ktg, family_allowance, withholding_tax or exchange_rate.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("legal-parameters/{topic}/{year:int}", Name = "payroll.legal-parameters.save")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayrollLegalParameterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveLegalParameters(string topic, int year, [FromBody] JsonElement body, [FromServices] IValidator<SavePayrollLegalParametersCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PayrollWorkforcePayload.LegalParametersAsync(topic, year, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }
}
