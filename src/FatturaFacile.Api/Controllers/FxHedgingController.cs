// <copyright file="FxHedgingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FxHedging.Options;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The enumerations and defaults of the FX hedging, securities and group treasury screens, module "treasury".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fx-hedging")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class FxHedgingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module of the treasury, shared by every FX hedging route.</summary>
    public const string Module = "treasury";

    /// <summary>Gets the enumerations and defaults of the screens.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The options.</returns>
    [HttpGet("options", Name = "fx-hedging.options")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FxOptionsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Options(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetFxOptionsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
