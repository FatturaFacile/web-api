// <copyright file="ObservabilityAlertRulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Observability;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Observability;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Alert rules; platform administrators only.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localised messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ObservabilityRoutes.Admin + "/alert-rules")]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
public sealed class ObservabilityAlertRulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Every alert rule with its unresolved incidents.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "admin.observability.alert-rules.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AlertRuleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListAlertRulesQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("listed", "Records retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Creates an alert rule. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="command">The new values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "admin.observability.alert-rules.store")]
    [ProducesResponseType<ApiResponse<AlertRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] SaveAlertRuleCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, await TextAsync("created", "The record was created.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>One alert rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "admin.observability.alert-rules.show")]
    [ProducesResponseType<ApiResponse<AlertRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAlertRuleQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes an alert rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="command">The new values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "admin.observability.alert-rules.update")]
    [ProducesResponseType<ApiResponse<AlertRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> Update(Guid id, [FromBody] SaveAlertRuleCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return UpdateCoreAsync(id, command, cancellationToken);
    }

    /// <summary>Deletes an alert rule and resolves its incidents.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "admin.observability.alert-rules.destroy")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteAlertRuleCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, await TextAsync("deleted", "The record was deleted.", cancellationToken).ConfigureAwait(false)));
    }

    private async Task<IActionResult> UpdateCoreAsync(Guid id, SaveAlertRuleCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command with { Id = id }, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("saved", "The observability settings were saved.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("observability.messages." + key, fallback, cancellationToken);
}
