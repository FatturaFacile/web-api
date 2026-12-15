// <copyright file="CreditScoresController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CreditManagement;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The credit scores of the customers and the credit limit they support, module "credit-management".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/credit-management")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CreditScoresController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CreditScorecardController.Module;

    /// <summary>Lists the scores, the latest first. Query filter: customer_id.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of scores, or the distinct values of a column.</returns>
    [HttpGet("scores", Name = "credit-management.scores.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ScoreDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = Request.Query;
        var result = await mediator.Send(new ListScoresQuery(GridRequestReader.Read(query), query["customer_id"]), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("credit_management.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Scores a customer today and keeps the result. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The score.</returns>
    [HttpPost("scores", Name = "credit-management.scores.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScoreDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateScoreCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.ScoreAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.score_saved", "The customer was scored.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gets a score.</summary>
    /// <param name="id">The score.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored score with its breakdown.</returns>
    [HttpGet("scores/{id:guid}", Name = "credit-management.scores.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ScoreDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetScoreQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Gets the credit limit the latest score of the customer supports: a share of the turnover of the last twelve months
    /// divided by four, capped by the ceiling of the band and rounded down to the hundred.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proposal.</returns>
    [HttpGet("customers/{customerId:guid}/limit-proposal", Name = "credit-management.customers.limit-proposal")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LimitProposalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Proposal(Guid customerId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLimitProposalQuery(customerId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
