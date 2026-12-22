// <copyright file="IntrastatPeriodicityController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Intrastat;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The periodicity advice of INTRASTAT (Laravel "PeriodicityController", module "intrastat").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/intrastat/periodicity")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IntrastatPeriodicityController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = IntrastatCodesController.Module;

    /// <summary>Tells whether the sales can be declared every quarter from a quarter on, from what was declared in the four quarters before.</summary>
    /// <param name="year">The year of the quarter; required.</param>
    /// <param name="quarter">The quarter (1-4); required.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "intrastat.periodicity")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntrastatPeriodicityAdviceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Show([FromQuery] int? year, [FromQuery] int? quarter, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetIntrastatPeriodicityQuery(year, quarter), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("intrastat.message.periodicity_loaded", "Periodicity advice", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
