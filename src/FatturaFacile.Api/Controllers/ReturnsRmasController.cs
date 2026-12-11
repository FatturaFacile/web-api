// <copyright file="ReturnsRmasController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Returns;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Returns.Rmas;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The return authorisations (RMA) of goods sold on an invoice or a sales order, module "returns" (Laravel "RmaController"):
/// request, change, approval, refusal, receipt, inspection, resolution and closing, and the documents a customer can return against.
/// Send an "Idempotency-Key" header on the changes to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ReturnsModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReturnsRmasController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the return authorisations as a grid page, the latest request first.</summary>
    /// <param name="filters">The optional filters: status, customer, reason, search and period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of return authorisations, or the distinct values of a column.</returns>
    [HttpGet("rmas", Name = "returns.rmas.index")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RmaDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] RmaFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>Lists the invoices and the sales orders of a customer a return can be requested against.</summary>
    /// <param name="contactId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents with the quantity of every line that can still be returned.</returns>
    [HttpGet("sources", Name = "returns.sources")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RmaSourceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sources([FromQuery(Name = "contact_id")] string? contactId, CancellationToken cancellationToken)
    {
        var sources = await mediator.Send(new ListRmaSourcesQuery(contactId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(sources, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Requests the return of goods sold on an invoice or a sales order; a request after the return window needs an approver who overrides it.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return authorisation with its lines.</returns>
    [HttpPost("rmas", Name = "returns.rmas.store")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RmaDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateRmaCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RmaPayload.NewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var created = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.rma_saved", "The return authorisation was saved.", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("returns.rmas.show", new { id = created.Id, version = "1" }, ApiResponse.Success(created, message));
    }

    /// <summary>Gets a return authorisation with its lines.</summary>
    /// <param name="id">The return authorisation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return authorisation with its lines.</returns>
    [HttpGet("rmas/{id:guid}", Name = "returns.rmas.show")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<RmaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var rma = await mediator.Send(new GetRmaQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rma, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes a requested return authorisation: reason, day, notes and lines.</summary>
    /// <param name="id">The return authorisation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return authorisation with its lines.</returns>
    [HttpPut("rmas/{id:guid}", Name = "returns.rmas.update")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RmaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRmaCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RmaPayload.ChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rma = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.rma_saved", "The return authorisation was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rma, message));
    }

    /// <summary>Authorises a requested return; only an approver of the returns can.</summary>
    /// <param name="id">The return authorisation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return authorisation with its lines.</returns>
    [HttpPost("rmas/{id:guid}/approve", Name = "returns.rmas.approve")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RmaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ApproveRmaCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RmaPayload.ApproveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rma = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.rma_approved", "The return authorisation was approved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rma, message));
    }

    /// <summary>Refuses a return that is requested, approved or inspected; only an approver of the returns can.</summary>
    /// <param name="id">The return authorisation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return authorisation with its lines.</returns>
    [HttpPost("rmas/{id:guid}/reject", Name = "returns.rmas.reject")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RmaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RejectRmaCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RmaPayload.RejectAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rma = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.rma_rejected", "The return authorisation was rejected.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rma, message));
    }

    /// <summary>Records the goods of an approved return arriving in a warehouse; a line left out is received in full.</summary>
    /// <param name="id">The return authorisation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return authorisation with its lines.</returns>
    [HttpPost("rmas/{id:guid}/receive", Name = "returns.rmas.receive")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RmaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receive(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReceiveRmaCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RmaPayload.ReceiveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rma = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.rma_received", "The goods of the return authorisation were received.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rma, message));
    }

    /// <summary>Inspects the received goods and decides the disposition of every received line.</summary>
    /// <param name="id">The return authorisation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return authorisation with its lines.</returns>
    [HttpPost("rmas/{id:guid}/inspect", Name = "returns.rmas.inspect")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RmaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Inspect(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<InspectRmaCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RmaPayload.InspectAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rma = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.rma_inspected", "The return authorisation was inspected.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rma, message));
    }

    /// <summary>Settles an inspected return with a refund, a credit note reference, a replacement or a repair; only an approver of the returns can.</summary>
    /// <param name="id">The return authorisation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return authorisation with its lines.</returns>
    [HttpPost("rmas/{id:guid}/resolve", Name = "returns.rmas.resolve")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RmaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Resolve(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ResolveRmaCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RmaPayload.ResolveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rma = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.rma_resolved", "The return authorisation was resolved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rma, message));
    }

    /// <summary>Closes a resolved or rejected return; a closed return is final.</summary>
    /// <param name="id">The return authorisation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return authorisation with its lines.</returns>
    [HttpPost("rmas/{id:guid}/close", Name = "returns.rmas.close")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RmaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, CancellationToken cancellationToken)
    {
        var rma = await mediator.Send(new CloseRmaCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.rma_closed", "The return authorisation was closed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rma, message));
    }

    private async Task<IActionResult> ListAsync(RmaFilterQuery filters, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRmasQuery(GridRequestReader.Read(Request.Query), filters.Status, filters.ContactId, filters.ReasonCode, filters.Search, filters.From, filters.To), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("returns.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private Task<string> LoadedAsync(CancellationToken cancellationToken) =>
        messages.TranslateAsync("returns.messages.loaded", "Data retrieved successfully.", cancellationToken);
}
