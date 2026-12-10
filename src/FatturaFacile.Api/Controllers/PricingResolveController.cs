// <copyright file="PricingResolveController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Pricing;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Pricing.Resolution;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The real-time price simulation: resolved unit prices, discounts, promotions, rounding, margin and the rule trace, module
/// "pricing" (Laravel "PricingResolveController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/pricing/resolve")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PricingResolveController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Resolves the prices of a cart. The call writes nothing; it is a POST like in Laravel, so it needs the same module write access.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolution.</returns>
    [HttpPost("", Name = "pricing.resolve")]
    [ModuleAccess(PricingItemsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ResolveResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Resolve([FromBody] JsonElement body, [FromServices] IValidator<ResolvePricingQuery> validator, CancellationToken cancellationToken)
    {
        var query = await PricingPayload.ResolveAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", "price_resolution", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
