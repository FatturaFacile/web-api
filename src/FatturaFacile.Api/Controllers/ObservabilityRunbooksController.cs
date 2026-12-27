// <copyright file="ObservabilityRunbooksController.cs" company="Fattura Facile">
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

/// <summary>Runbooks of the alert rules; platform administrators only.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localised messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ObservabilityRoutes.Admin + "/runbooks")]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
public sealed class ObservabilityRunbooksController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the runbooks.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "admin.observability.runbooks.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RunbookDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRunbooksQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("listed", "Records retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Creates a runbook. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="command">The new values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "admin.observability.runbooks.store")]
    [ProducesResponseType<ApiResponse<RunbookDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] SaveRunbookCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, await TextAsync("created", "The record was created.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>One runbook.</summary>
    /// <param name="id">The runbook.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "admin.observability.runbooks.show")]
    [ProducesResponseType<ApiResponse<RunbookDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRunbookQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes a runbook.</summary>
    /// <param name="id">The runbook.</param>
    /// <param name="command">The new values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "admin.observability.runbooks.update")]
    [ProducesResponseType<ApiResponse<RunbookDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> Update(Guid id, [FromBody] SaveRunbookCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return UpdateCoreAsync(id, command, cancellationToken);
    }

    /// <summary>Deletes a runbook.</summary>
    /// <param name="id">The runbook.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "admin.observability.runbooks.destroy")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteRunbookCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, await TextAsync("deleted", "The record was deleted.", cancellationToken).ConfigureAwait(false)));
    }

    private async Task<IActionResult> UpdateCoreAsync(Guid id, SaveRunbookCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command with { Id = id }, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("saved", "The observability settings were saved.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("observability.messages." + key, fallback, cancellationToken);
}
