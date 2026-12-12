// <copyright file="TreasuryPagoPaNoticesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.PagoPa;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The pagoPA payment notices of the receivables, module "treasury" (Laravel "PagoPaNoticeController"): issue a notice with its IUV,
/// notice code and QR payload, cancel it, record its payment.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/pagopa-notices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryPagoPaNoticesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Lists the pagoPA notices, newest first, optionally by status.</summary>
    /// <param name="status">The status to keep: pending, paid, expired or cancelled.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of notices, or the distinct values of a column.</returns>
    [HttpGet("", Name = "treasury.pagopa-notices.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PagoPaNoticeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPagoPaNoticesQuery(GridRequestReader.Read(Request.Query), status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.pagopa_notices_retrieved", "pagoPA notices", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Issues a pending notice with a fresh IUV (13 digits) and the notice code derived from it (18 digits). Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="body">The notice.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the notice.</returns>
    [HttpPost("", Name = "treasury.pagopa-notices.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PagoPaNoticeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreatePagoPaNoticeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.CreatePagoPaNoticeAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var notice = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.pagopa_notice_issued", "pagoPA notice issued", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(notice, message));
    }

    /// <summary>Shows a pagoPA notice.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice as it is now.</returns>
    [HttpGet("{id:guid}", Name = "treasury.pagopa-notices.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PagoPaNoticeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var notice = await mediator.Send(new GetPagoPaNoticeQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.pagopa_notice_retrieved", "pagoPA notice", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(notice, message));
    }

    /// <summary>Cancels a pending notice. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice, cancelled.</returns>
    [HttpPost("{id:guid}/cancel", Name = "treasury.pagopa-notices.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PagoPaNoticeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var notice = await mediator.Send(new CancelPagoPaNoticeCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.pagopa_notice_cancelled", "pagoPA notice cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(notice, message));
    }

    /// <summary>Records the payment of a pending notice. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice, paid.</returns>
    [HttpPost("{id:guid}/mark-paid", Name = "treasury.pagopa-notices.mark-paid")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PagoPaNoticeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MarkPaid(Guid id, CancellationToken cancellationToken)
    {
        var notice = await mediator.Send(new MarkPagoPaNoticePaidCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.pagopa_notice_marked_paid", "pagoPA notice marked as paid", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(notice, message));
    }

    /// <summary>Shows the string encoded in the QR code printed on a notice.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payload.</returns>
    [HttpGet("{id:guid}/qr-payload", Name = "treasury.pagopa-notices.qr-payload")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PagoPaQrPayloadDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> QrPayload(Guid id, CancellationToken cancellationToken)
    {
        var payload = await mediator.Send(new GetPagoPaQrPayloadQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.pagopa_qr_payload_retrieved", "pagoPA QR payload", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(payload, message));
    }
}
