// <copyright file="RmaEngineRmasController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.RmaEngine;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.RmaEngine.Authorizations;
using FatturaFacile.Application.RmaEngine.Inspection;
using FatturaFacile.Application.RmaEngine.Labels;
using FatturaFacile.Application.RmaEngine.Queue;
using FatturaFacile.Application.RmaEngine.Settlement;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The RMA authorisations of the RMA engine, module "rma_engine" (Laravel "RmaController"): the queue, the request, the detail, the
/// approval or refusal with the prepaid return label and the printable label. Send an "Idempotency-Key" header on the changes to make
/// retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(RmaEngineModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class RmaEngineRmasController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the queue of returns as a grid page, newest request first (oldest first with "sort=aging").</summary>
    /// <param name="filters">The optional filters: status, stage, channel, carrier, aging, legal entity, fiscal country, customer, search and period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of returns, or the distinct values of a column.</returns>
    [HttpGet("rmas", Name = "rma_engine.rmas.index")]
    [ModuleAccess(RmaEngineModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RmaAuthorizationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] RmaQueueFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>Opens a return request against an invoice or a sales order; a request after the return window needs an approver who overrides it.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return with its lines.</returns>
    [HttpPost("rmas", Name = "rma_engine.rmas.store")]
    [ModuleAccess(RmaEngineModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RmaAuthorizationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateRmaAuthorizationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RmaEnginePayload.NewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var created = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rma_engine.messages.created", "The return request was opened.", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("rma_engine.rmas.show", new { id = created.Id, version = "1" }, ApiResponse.Success(created, message));
    }

    /// <summary>Gets a return with its lines, history and generated documents.</summary>
    /// <param name="id">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The detail view.</returns>
    [HttpGet("rmas/{id:guid}", Name = "rma_engine.rmas.show")]
    [ModuleAccess(RmaEngineModule.Code)]
    [ProducesResponseType<ApiResponse<RmaAuthorizationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var rma = await mediator.Send(new GetRmaAuthorizationQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rma, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Approves a return, or refuses it with a reason, and books the prepaid return label; only an approver can.</summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return with its lines.</returns>
    [HttpPost("rmas/{id:guid}/approve", Name = "rma_engine.rmas.approve")]
    [ModuleAccess(RmaEngineModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RmaAuthorizationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ApproveRmaAuthorizationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RmaEnginePayload.ApproveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rma = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = command.RejectionReason.Value is null
            ? await messages.TranslateAsync("rma_engine.messages.approved", "The return was approved.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("rma_engine.messages.rejected", "The return was refused.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rma, message));
    }

    /// <summary>
    /// Receives the returned goods and inspects them.
    /// </summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The received return.</returns>
    [HttpPost("rmas/{id:guid}/receive-inspect", Name = "rma_engine.rmas.receive-inspect")]
    [ModuleAccess(RmaEngineModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RmaAuthorizationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReceiveInspect(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReceiveInspectRmaCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RmaEnginePayload.ReceiveInspectAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rma = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rma_engine.messages.received", "The return was received and inspected.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rma, message));
    }

    /// <summary>
    /// Previews the settlement of an inspected return; nothing is saved.
    /// </summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    [HttpPost("rmas/{id:guid}/settlement/preview", Name = "rma_engine.rmas.settlement.preview")]
    [ModuleAccess(RmaEngineModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RmaSettlementPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PreviewSettlement(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PreviewRmaSettlementQuery> validator, CancellationToken cancellationToken)
    {
        var query = await RmaEnginePayload.PreviewAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var plan = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(plan, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Settles an inspected return financially.
    /// </summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settled return.</returns>
    [HttpPost("rmas/{id:guid}/settle", Name = "rma_engine.rmas.settle")]
    [ModuleAccess(RmaEngineModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RmaAuthorizationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Settle(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SettleRmaCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RmaEnginePayload.SettleAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rma = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rma_engine.messages.settled", "The return was settled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rma, message));
    }

    /// <summary>Books the prepaid return label of an approved return and moves it to in transit.</summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return with its waybill.</returns>
    [HttpPost("rmas/{id:guid}/label", Name = "rma_engine.rmas.label.store")]
    [ModuleAccess(RmaEngineModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RmaAuthorizationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreLabel(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<GenerateRmaLabelCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RmaEnginePayload.LabelAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rma = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rma_engine.messages.label_booked", "The return label was booked.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rma, message));
    }

    /// <summary>Gets the printable return label with the scannable RMA barcode, as HTML.</summary>
    /// <param name="id">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The markup of the label.</returns>
    [HttpGet("rmas/{id:guid}/label", Name = "rma_engine.rmas.label.show")]
    [ModuleAccess(RmaEngineModule.Code)]
    [Produces("text/html")]
    [ProducesResponseType<string>(StatusCodes.Status200OK, "text/html")]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ShowLabel(Guid id, CancellationToken cancellationToken)
    {
        var html = await mediator.Send(new GetRmaLabelQuery(id), cancellationToken).ConfigureAwait(false);
        return Content(html, "text/html; charset=UTF-8");
    }

    private async Task<IActionResult> ListAsync(RmaQueueFilterQuery filters, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRmaQueueQuery(GridRequestReader.Read(Request.Query), filters.ToFilter()), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("rma_engine.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private Task<string> LoadedAsync(CancellationToken cancellationToken) =>
        messages.TranslateAsync("rma_engine.messages.loaded", "Data retrieved successfully.", cancellationToken);
}
