// <copyright file="CreditScorecardController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CreditManagement;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.CreditManagement.Scorecard;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The scorecard factors and rating bands of the credit scoring, module "credit-management".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/credit-management/scorecard")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CreditScorecardController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module of the credit management.</summary>
    public const string Module = "credit-management";

    /// <summary>Lists the scorecard factors in calculation order.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of factors, or the distinct values of a column.</returns>
    [HttpGet("factors", Name = "credit-management.factors.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ScorecardFactorDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Factors(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListScorecardFactorsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Adds a factor to the scorecard. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved factor.</returns>
    [HttpPost("factors", Name = "credit-management.factors.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScorecardFactorDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreFactor([FromBody] JsonElement body, [FromServices] IValidator<CreateScorecardFactorCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.FactorAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.factor_saved", "The scorecard factor was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a scorecard factor. Scores already stored keep the weights they were computed with.</summary>
    /// <param name="id">The factor.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved factor.</returns>
    [HttpPut("factors/{id:guid}", Name = "credit-management.factors.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScorecardFactorDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateFactor(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateScorecardFactorCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.FactorChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.factor_saved", "The scorecard factor was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a scorecard factor (soft delete).</summary>
    /// <param name="id">The factor.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("factors/{id:guid}", Name = "credit-management.factors.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyFactor(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteScorecardFactorCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the rating bands, from the lowest score range to the highest.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of bands, or the distinct values of a column.</returns>
    [HttpGet("bands", Name = "credit-management.bands.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RatingBandDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Bands(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRatingBandsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Adds a rating band. Score ranges (0-100) and codes cannot overlap with another band. The multiplier and the ceiling drive
    /// the automatic limit proposal: multiplier times the quarterly turnover, capped by the ceiling. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved band.</returns>
    [HttpPost("bands", Name = "credit-management.bands.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RatingBandDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreBand([FromBody] JsonElement body, [FromServices] IValidator<CreateRatingBandCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.BandAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.band_saved", "The rating band was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a rating band.</summary>
    /// <param name="id">The band.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved band.</returns>
    [HttpPut("bands/{id:guid}", Name = "credit-management.bands.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RatingBandDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateBand(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRatingBandCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.BandChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.band_saved", "The rating band was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a rating band (soft delete).</summary>
    /// <param name="id">The band.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("bands/{id:guid}", Name = "credit-management.bands.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyBand(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRatingBandCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Creates the default factors and rating bands (A to E); refused when the company already has a factor or a band.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>How many factors and bands were created.</returns>
    [HttpPost("defaults", Name = "credit-management.scorecard.defaults")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScorecardDefaultsDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Defaults(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SeedScorecardDefaultsCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.defaults_created", "The default scorecard was created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    private async Task<IActionResult> ListedAsync<T>(FatturaFacile.Application.Grid.GridResult<T> result, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("credit_management.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
