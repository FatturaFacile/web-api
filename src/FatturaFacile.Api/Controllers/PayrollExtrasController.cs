// <copyright file="PayrollExtrasController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PayrollManagement;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Responses;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The estimates of the payroll module. Reading needs "payroll.read"; nothing is stored.</summary>
/// <param name="messages">The translated messages.</param>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/payroll")]
[Produces("application/json")]
public sealed class PayrollExtrasController(ResourceMessages messages) : PayrollResponseController(messages)
{
    private const string Module = "payroll";

    /// <summary>Estimates the pay of a hire and the cost of the employer from an annual gross salary or a target net salary (exactly one of annual_gross and target_net_monthly).</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("hiring-simulations", Name = "payroll.hiring-simulations.store")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<HiringSimulationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SimulateHiring([FromBody] JsonElement body, [FromServices] IValidator<SimulateHiringQuery> validator, CancellationToken cancellationToken)
    {
        var query = await PayrollWorkforcePayload.HiringAsync(body, validator, cancellationToken).ConfigureAwait(false);
        // Simulated here without a request through the pipeline, so the values are validated here as well
        await validator.ValidateAndThrowAsync(query, cancellationToken).ConfigureAwait(false);
        return await LoadedAsync(HiringSimulator.Simulate(query), cancellationToken).ConfigureAwait(false);
    }
}
