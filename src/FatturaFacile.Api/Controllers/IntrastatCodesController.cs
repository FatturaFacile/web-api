// <copyright file="IntrastatCodesController.cs" company="Fattura Facile">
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

/// <summary>The code lists of the INTRASTAT forms (Laravel "CodeListController", module "intrastat").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/intrastat/codes")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IntrastatCodesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module of INTRASTAT.</summary>
    public const string Module = "intrastat";

    /// <summary>Lists the code lists: flows, periodicities, natures of the transaction, delivery terms, modes of transport and so on.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "intrastat.codes")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntrastatCodesDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetIntrastatCodesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("intrastat.message.codes_loaded", "INTRA code lists", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
