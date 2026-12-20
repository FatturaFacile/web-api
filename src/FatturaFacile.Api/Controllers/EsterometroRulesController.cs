// <copyright file="EsterometroRulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Esterometro;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Esterometro;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The classification rules of the esterometro module (Laravel "ClassificationRuleController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/esterometro/rules")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class EsterometroRulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the global rules and the rules of the company, by priority.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "esterometro.rules.index")]
    [ModuleAccess(EsterometroSelfInvoicesController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SelfInvoiceRuleDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSelfInvoiceRulesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.rules_listed", "Classification rules retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a rule of the company.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("", Name = "esterometro.rules.store")]
    [ModuleAccess(EsterometroSelfInvoicesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SelfInvoiceRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveSelfInvoiceRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EsterometroPayload.RuleAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.rule_created", "Classification rule created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a rule of the company; global rules cannot be changed.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "esterometro.rules.update")]
    [ModuleAccess(EsterometroSelfInvoicesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SelfInvoiceRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveSelfInvoiceRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EsterometroPayload.RuleAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.rule_updated", "Classification rule updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a rule of the company; global rules cannot be deleted.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "esterometro.rules.destroy")]
    [ModuleAccess(EsterometroSelfInvoicesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSelfInvoiceRuleCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.rule_deleted", "Classification rule deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
