// <copyright file="DebtCollectionExclusionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DebtCollection;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DebtCollection.Exclusions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The exclusions of customers and open items from dunning (dispute, legal hold, other), module "debt_collection".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/debt-collection/exclusions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DebtCollectionExclusionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = DebtCollectionPoliciesController.Module;

    /// <summary>Lists the exclusions, newest first. Query filters: customer_id and active.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exclusions.</returns>
    [HttpGet(Name = "debt-collection.exclusions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExclusionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(DebtLegalPayload.Exclusions(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("debt_collection.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Excludes a customer, or one of its open items, from dunning. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exclusion.</returns>
    [HttpPost(Name = "debt-collection.exclusions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExclusionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateExclusionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DebtLegalPayload.ExclusionAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("debt_collection.messages.exclusion_saved", "The exclusion was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Lifts an exclusion, with a note.</summary>
    /// <param name="id">The exclusion.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The released exclusion.</returns>
    [HttpPost("{id:guid}/release", Name = "debt-collection.exclusions.release")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExclusionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Release(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReleaseExclusionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DebtLegalPayload.ReleaseAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("debt_collection.messages.exclusion_released", "The exclusion was released.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
