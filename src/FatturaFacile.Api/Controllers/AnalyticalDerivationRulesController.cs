// <copyright file="AnalyticalDerivationRulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AnalyticalAccounting;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AnalyticalAccounting.Derivation;
using FatturaFacile.Application.AnalyticalAccounting.Rules;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The prioritized rules that derive the analytical dimensions of a ledger posting (Mod 018), module "analytical_accounting".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/analytical/derivation-rules")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AnalyticalDerivationRulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = AnalyticalCentersController.Module;

    /// <summary>Lists the derivation rules by priority and name, a page at a time.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of rules.</returns>
    [HttpGet(Name = "analytical.rules.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DerivationRuleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRulesQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("analyticalApi.message.rules", "Derivation rules", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Shows the dimensions the active rules would derive for a posting line (criteria and chosen "explicit" dimensions in the body), without writing anything.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dimensions with their provenance and the rules used.</returns>
    [HttpPost("test", Name = "analytical.rules.test")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DerivationResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Test([FromBody] JsonElement body, [FromServices] IValidator<TestDerivationQuery> validator, CancellationToken cancellationToken)
    {
        var query = await AnalyticalDriverPayload.DerivationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.derivation_test", "Derivation preview", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets one derivation rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule as it is stored.</returns>
    [HttpGet("{id:guid}", Name = "analytical.rules.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DerivationRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRuleQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.rule", "Derivation rule", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a derivation rule. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new rule.</returns>
    [HttpPost(Name = "analytical.rules.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DerivationRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AnalyticalPayload.RuleAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.rule_saved", "Derivation rule saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a derivation rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved rule.</returns>
    [HttpPut("{id:guid}", Name = "analytical.rules.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DerivationRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AnalyticalPayload.RuleChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.rule_saved", "Derivation rule saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a derivation rule (soft delete).</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("{id:guid}", Name = "analytical.rules.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRuleCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
