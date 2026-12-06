// <copyright file="ProcurementToleranceRulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The tolerance rules of the invoice matching (Laravel "InvoiceMatchToleranceRuleController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/invoice-matching/tolerance-rules")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementToleranceRulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the rules, the most specific first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    [HttpGet("", Name = "procurement.invoice-matching.tolerance-rules.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InvoiceMatchToleranceRuleDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var rules = await mediator.Send(new ListToleranceRulesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.tolerance_rules_retrieved", "Tolerance rules retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rules, message));
    }

    /// <summary>
    /// Creates a rule. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule.</returns>
    [HttpPost("", Name = "procurement.invoice-matching.tolerance-rules.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceMatchToleranceRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateToleranceRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ToleranceRulePayload.Parse(body).EnsureCreateAsync(validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.tolerance_rule_created", "Tolerance rule created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(rule, message));
    }

    /// <summary>
    /// Replaces a rule. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The rule of the route.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule.</returns>
    [HttpPut("{id:guid}", Name = "procurement.invoice-matching.tolerance-rules.update")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceMatchToleranceRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateToleranceRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ToleranceRulePayload.Parse(body).EnsureUpdateAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.tolerance_rule_updated", "Tolerance rule updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rule, message));
    }

    /// <summary>
    /// Deletes a rule (the record is kept as deleted).
    /// </summary>
    /// <param name="id">The rule of the route.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "procurement.invoice-matching.tolerance-rules.destroy")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteToleranceRuleCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.tolerance_rule_deleted", "Tolerance rule deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
