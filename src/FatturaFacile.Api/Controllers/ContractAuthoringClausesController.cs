// <copyright file="ContractAuthoringClausesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ContractAuthoring;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ContractAuthoring.Clauses;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The clause library of the contract authoring, module "contracts" (Laravel "ClauseController"): clauses with immutable
/// versions, an approval status and ranked fallback wordings.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contract-authoring/clauses")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContractAuthoringClausesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = ClmClauseTemplatesController.Module;

    /// <summary>Lists the clauses of the library by code. The legacy filters "status", "category" and "q" (code or title) narrow the list.</summary>
    /// <param name="status">The state to keep.</param>
    /// <param name="category">The category to keep.</param>
    /// <param name="q">The text to look for in the code and the title.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of clauses, or the distinct values of a column.</returns>
    [HttpGet("", Name = "contract-authoring.clauses.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContractClauseDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "category")] string? category,
        [FromQuery(Name = "q")] string? q,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListContractClausesQuery(GridRequestReader.Read(Request.Query), new ContractClauseFilter(status, category, q)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("contract_authoring.messages.clauses_retrieved", "Clauses", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a clause with its first wording (version 1, state draft). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The code, the title, the category, the first text and the change note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the clause.</returns>
    [HttpPost("", Name = "contract-authoring.clauses.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractClauseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] CreateContractClauseCommand body, CancellationToken cancellationToken)
    {
        var clause = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.clause_created", "Clause created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(clause, message));
    }

    /// <summary>Shows a clause with every version and fallback.</summary>
    /// <param name="id">The clause.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The clause with its versions and fallbacks.</returns>
    [HttpGet("{id:guid}", Name = "contract-authoring.clauses.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ContractClauseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var clause = await mediator.Send(new GetContractClauseQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.clause_retrieved", "Clause", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(clause, message));
    }

    /// <summary>
    /// Changes the code, the title or the category of a clause; the wording changes through new versions. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The clause.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved clause.</returns>
    [HttpPut("{id:guid}", Name = "contract-authoring.clauses.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractClauseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateContractClauseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ContractAuthoringPayload.UpdateClauseAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var clause = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.clause_updated", "Clause updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(clause, message));
    }

    /// <summary>
    /// Adds a new wording to a clause; earlier versions stay unchanged and a retired clause takes no versions. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The clause.</param>
    /// <param name="body">The text and the change note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the clause and its new version.</returns>
    [HttpPost("{id:guid}/versions", Name = "contract-authoring.clauses.versions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractClauseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddVersion(Guid id, [FromBody] AddContractClauseVersionCommand body, CancellationToken cancellationToken)
    {
        var clause = await mediator.Send(ContractAuthoringBinding.With(body, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.clause_version_added", "Clause version added", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(clause, message));
    }

    /// <summary>
    /// Moves a clause to draft, approved or retired. A clause without a version cannot be approved; a retired one is final.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The clause.</param>
    /// <param name="body">The new state.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The clause in its new state.</returns>
    [HttpPost("{id:guid}/status", Name = "contract-authoring.clauses.status")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractClauseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transition(Guid id, [FromBody] TransitionContractClauseCommand body, CancellationToken cancellationToken)
    {
        var clause = await mediator.Send(ContractAuthoringBinding.With(body, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.clause_status_changed", "Clause status changed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(clause, message));
    }

    /// <summary>
    /// Adds a ranked fallback wording (rank 1 is tried first; the next free rank when omitted). Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The clause.</param>
    /// <param name="body">The title, the text, the rank and the approval flag.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the clause and its fallbacks.</returns>
    [HttpPost("{id:guid}/fallbacks", Name = "contract-authoring.clauses.fallbacks.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractClauseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddFallback(Guid id, [FromBody] AddContractClauseFallbackCommand body, CancellationToken cancellationToken)
    {
        var clause = await mediator.Send(ContractAuthoringBinding.With(body, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.clause_fallback_added", "Clause fallback added", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(clause, message));
    }

    /// <summary>Removes a fallback wording of a clause (a soft delete).</summary>
    /// <param name="id">The clause.</param>
    /// <param name="fallbackId">The fallback.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204 with no content.</returns>
    [HttpDelete("{id:guid}/fallbacks/{fallbackId:guid}", Name = "contract-authoring.clauses.fallbacks.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyFallback(Guid id, Guid fallbackId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteContractClauseFallbackCommand(id, fallbackId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
