// <copyright file="DebtCollectionController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DebtCollection;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DebtCollection.Calculation;
using FatturaFacile.Application.DebtCollection.Lookups;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The option lists and the interest calculation of the dunning module, module "debt_collection".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/debt-collection")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DebtCollectionController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = DebtCollectionPoliciesController.Module;

    /// <summary>Gets the option lists of the dunning module: levels, channels, jurisdictions, statuses, interest bases and the like.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lookups.</returns>
    [HttpGet("lookups", Name = "debt-collection.lookups")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LookupsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Lookups(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLookupsQuery(), cancellationToken).ConfigureAwait(false);
        return await LoadedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Calculates the interest and the fee of an open item (receivable_item_id) or of an amount and a due date typed in, period by period
    /// when the rate changed. Nothing is saved.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The breakdown.</returns>
    [HttpPost("calculate", Name = "debt-collection.calculate")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<InterestCalculationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Calculate([FromBody] JsonElement body, [FromServices] IValidator<CalculateInterestQuery> validator, CancellationToken cancellationToken)
    {
        var query = await DebtCollectionPayload.CalculationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await LoadedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> LoadedAsync<T>(T data, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("debt_collection.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
