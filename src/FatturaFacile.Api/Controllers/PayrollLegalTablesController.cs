// <copyright file="PayrollLegalTablesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PayrollManagement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The legal tables of the payroll module: the annual parameters (contribution rates, ceilings, thresholds) by country and
/// year. Reading needs "payroll.read" and changing needs "payroll.write". Send an "Idempotency-Key" header to make the retries
/// of a write safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/payroll")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PayrollLegalTablesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "payroll";

    /// <summary>Lists the legal figures by country and year, latest year first: the shared rows and the ones of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("annual-parameters", Name = "payroll.annual-parameters.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PayrollAnnualParameterDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AnnualParameters(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPayrollAnnualParametersQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("payroll.message.listed", "Payroll data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Saves the legal figures of a country and year for the company; a shared row of the same country and year stays as it is.</summary>
    /// <param name="country">The country code.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("annual-parameters/{country}/{year:int}", Name = "payroll.annual-parameters.save")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayrollAnnualParameterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveAnnualParameters(string country, int year, [FromBody] JsonElement body, [FromServices] IValidator<SavePayrollAnnualParametersCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PayrollDataPayload.AnnualParametersAsync(country, year, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payroll.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
