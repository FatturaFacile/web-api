// <copyright file="FiscalRulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.FiscalEngine;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FiscalEngine.Rules;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The effective-dated fiscal rule table: shared statutory rows are read-only, company rows can be changed.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal-engine/rules")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class FiscalRulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the rules.</summary>
    /// <param name="country">The country filter.</param>
    /// <param name="ruleType">The kind filter.</param>
    /// <param name="code">The code filter.</param>
    /// <param name="on">The date the rules must be valid on.</param>
    /// <param name="perPage">The page size (50 by default, at most 100).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "fiscal-engine.rules.index")]
    [ModuleAccess(FiscalEngineController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FiscalRuleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery] string? country,
        [FromQuery(Name = "rule_type")] string? ruleType,
        [FromQuery] string? code,
        [FromQuery] string? on,
        [FromQuery(Name = "per_page")] string? perPage,
        CancellationToken cancellationToken)
    {
        var query = new ListFiscalRulesQuery(GridRequestReader.Read(Request.Query))
        {
            Country = country,
            RuleType = ruleType,
            Code = code,
            On = on,
            PerPage = perPage,
        };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("fiscal_engine.messages.listed", "Fiscal engine data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Gets a rule.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule.</returns>
    [HttpGet("{id:guid}", Name = "fiscal-engine.rules.show")]
    [ModuleAccess(FiscalEngineController.Module)]
    [ProducesResponseType<ApiResponse<FiscalRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var rule = await mediator.Send(new GetFiscalRuleQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_engine.messages.loaded", "Fiscal engine data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rule, message));
    }

    /// <summary>Adds a rule of the company. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The rule fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created rule.</returns>
    [HttpPost("", Name = "fiscal-engine.rules.store")]
    [ModuleAccess(FiscalEngineController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateFiscalRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FiscalEnginePayload.CreateRuleAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_engine.messages.created", "Fiscal rule created.", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("fiscal-engine.rules.show", new { id = rule.Id, version = "1" }, ApiResponse.Success(rule, message));
    }

    /// <summary>Changes a rule of the company.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule.</returns>
    [HttpPut("{id:guid}", Name = "fiscal-engine.rules.update")]
    [ModuleAccess(FiscalEngineController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateFiscalRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FiscalEnginePayload.UpdateRuleAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_engine.messages.updated", "Fiscal rule updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rule, message));
    }

    /// <summary>Deletes a rule of the company.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty success.</returns>
    [HttpDelete("{id:guid}", Name = "fiscal-engine.rules.destroy")]
    [ModuleAccess(FiscalEngineController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteFiscalRuleCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_engine.messages.deleted", "Fiscal rule deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
