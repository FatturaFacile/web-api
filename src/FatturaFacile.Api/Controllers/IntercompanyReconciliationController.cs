// <copyright file="IntercompanyReconciliationController.cs" company="Fattura Facile">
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
/// The reciprocal reconciliation of a consolidation group: batches, the quadrature matrix and the manual actions.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/intercompany")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IntercompanyReconciliationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "intercompany";
    private const string CsrfCategory = "Security";
    private const string CsrfRule = "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)";
    private const string CsrfReason = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.";

    /// <summary>The reconciliation batches of a group.</summary>
    /// <param name="groupId">The consolidation group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("groups/{groupId:guid}/reconciliation/batches", Name = "intercompany.reconciliation.batches")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<IntercompanyReconciliationBatchDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Batches(Guid groupId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListIntercompanyReconciliationBatchesQuery(groupId), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("listed", "List loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Runs the reciprocal reconciliation. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="groupId">The consolidation group.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("groups/{groupId:guid}/reconciliation/batches", Name = "intercompany.reconciliation.run")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyReconciliationBatchDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> Run(Guid groupId, [FromBody] JsonElement body, [FromServices] IValidator<RunIntercompanyReconciliationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.ReconciliationAsync(groupId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("reconciliationRun", "Reconciliation completed.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>A batch with its items, filtered by "anomaly_type", "status", "entity_a_tenant_id" and "entity_b_tenant_id".</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("reconciliation/batches/{id:guid}", Name = "intercompany.reconciliation.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntercompanyReconciliationBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Batch(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(IntercompanyPayload.Batch(id, Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The quadrature matrix at "as_of_date", today when absent.</summary>
    /// <param name="groupId">The consolidation group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("groups/{groupId:guid}/reconciliation/matrix", Name = "intercompany.reconciliation.matrix")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntercompanyMatrixDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Matrix(Guid groupId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetIntercompanyMatrixQuery(groupId) { AsOfDate = new QueryReader(Request.Query).ReadDate("as_of_date") }, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Matches an item by hand.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("reconciliation/items/{id:guid}/match", Name = "intercompany.reconciliation.match")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyReconciliationItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> Match(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<MatchIntercompanyItemCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.MatchAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("itemMatched", "Item matched.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Undoes the match of an item.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("reconciliation/items/{id:guid}/unmatch", Name = "intercompany.reconciliation.unmatch")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyReconciliationItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> Unmatch(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UnmatchIntercompanyItemCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("itemUnmatched", "Item unmatched.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Disputes an item.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("reconciliation/items/{id:guid}/dispute", Name = "intercompany.reconciliation.dispute")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyReconciliationItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> Dispute(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<DisputeIntercompanyItemCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.DisputeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("itemDisputed", "Item disputed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Writes off an item.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("reconciliation/items/{id:guid}/write-off", Name = "intercompany.reconciliation.write-off")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyReconciliationItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> WriteOff(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<WriteOffIntercompanyItemCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.WriteOffAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("itemWrittenOff", "Item written off.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adjusts an item.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("reconciliation/items/{id:guid}/adjust", Name = "intercompany.reconciliation.adjust")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyReconciliationItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> Adjust(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AdjustIntercompanyItemCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.AdjustAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("itemAdjusted", "Item adjusted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("intercompany.message." + key, fallback, cancellationToken);
}
