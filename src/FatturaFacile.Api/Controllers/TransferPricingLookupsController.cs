// <copyright file="TransferPricingLookupsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.TransferPricing;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Lookups of the transfer pricing screens.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(TransferPricingRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TransferPricingLookupsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The codes, group entities, cost centers and contacts of the screens.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dictionary", Name = "transfer-pricing.dictionary")]
    [ModuleAccess(TransferPricingRoutes.Module)]
    [ProducesResponseType<ApiResponse<TransferPricingLookupsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Dictionary(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTransferPricingLookupsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("transferPricing.message." + key, fallback, cancellationToken);
}
