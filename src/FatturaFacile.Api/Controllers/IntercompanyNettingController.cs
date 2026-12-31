// <copyright file="IntercompanyNettingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Intercompany;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Intercompany;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Netting (compensation) of the open intercompany items of two entities of a consolidation group.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/intercompany")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IntercompanyNettingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "intercompany";
    private const string CsrfCategory = "Security";
    private const string CsrfRule = "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)";
    private const string CsrfReason = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.";

    /// <summary>The netting runs of a group, filtered by "status".</summary>
    /// <param name="groupId">The consolidation group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("groups/{groupId:guid}/netting", Name = "intercompany.netting.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<IntercompanyNettingRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Runs(Guid groupId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListIntercompanyNettingRunsQuery(groupId) { Status = new QueryReader(Request.Query).ReadText("status") }, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("listed", "List loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Proposes the netting of two entities. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="groupId">The consolidation group.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("groups/{groupId:guid}/netting", Name = "intercompany.netting.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyNettingRunDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> Propose(Guid groupId, [FromBody] JsonElement body, [FromServices] IValidator<ProposeIntercompanyNettingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.NettingAsync(groupId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("nettingProposed", "Netting proposed.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>A netting run with its items.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("netting/{id:guid}", Name = "intercompany.netting.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntercompanyNettingRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Run(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetIntercompanyNettingRunQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Applies a draft netting.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("netting/{id:guid}/confirm", Name = "intercompany.netting.confirm")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyNettingRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> Confirm(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ConfirmIntercompanyNettingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.ConfirmNettingAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("nettingConfirmed", "Netting applied.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Cancels a draft netting.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("netting/{id:guid}/cancel", Name = "intercompany.netting.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyNettingRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CancelIntercompanyNettingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.CancelNettingAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("nettingCancelled", "Netting cancelled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("intercompany.message." + key, fallback, cancellationToken);
}
