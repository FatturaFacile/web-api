// <copyright file="DebtCollectionNoticesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DebtCollection;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DebtCollection.Notices;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The dunning notices (reminders and, later, the messa in mora): list, read, download the PDF and the export package, send on a channel,
/// cancel and record PEC receipts. Module "debt_collection".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/debt-collection/notices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DebtCollectionNoticesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = DebtCollectionPoliciesController.Module;

    /// <summary>Lists the notices, newest first. Query filters: customer_id, status, level, kind and batch_id.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of notices, or the distinct values of a column.</returns>
    [HttpGet(Name = "debt-collection.notices.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<NoticeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new ListNoticesQuery(GridRequestReader.Read(Request.Query), DebtNoticePayload.NoticeFilter(Request.Query));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("debt_collection.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Shows a notice with its lines and PEC receipts.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice with its lines and receipts.</returns>
    [HttpGet("{id:guid}", Name = "debt-collection.notices.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<NoticeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNoticeQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await Loaded(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Downloads the notice as a PDF in the language of the notice.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("{id:guid}/pdf", Name = "debt-collection.notices.pdf")]
    [ModuleAccess(Module)]
    [Produces("application/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Pdf(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetNoticePdfQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Downloads the export package of a notice: the PDF, the text sent and a manifest with the PEC Message-ID, the receipts and the calculation lines.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The zip.</returns>
    [HttpGet("{id:guid}/export", Name = "debt-collection.notices.export")]
    [ModuleAccess(Module)]
    [Produces("application/zip")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Export(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportNoticeQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>
    /// Sends a notice on its channel, or on the channel given in the body. A delivery failure is not an error of the request: the notice
    /// comes back with the status "failed" and its error.
    /// </summary>
    /// <param name="id">The notice.</param>
    /// <param name="body">The body, which may be empty: "channel".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice after the attempt.</returns>
    [HttpPost("{id:guid}/send", Name = "debt-collection.notices.send")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NoticeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Send(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<SendNoticeCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await DebtNoticePayload.SendAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("debt_collection.messages.notice_sent", "The notice was processed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Cancels a notice that was not sent and takes its items back to the level they had.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled notice.</returns>
    [HttpPost("{id:guid}/cancel", Name = "debt-collection.notices.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NoticeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelNoticeCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("debt_collection.messages.notice_cancelled", "The notice was cancelled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records a PEC acceptance or delivery receipt on a notice sent by certified e-mail.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice with its receipts.</returns>
    [HttpPost("{id:guid}/pec-receipts", Name = "debt-collection.notices.receipts")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NoticeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RecordReceipt(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordPecReceiptCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DebtNoticePayload.ReceiptAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("debt_collection.messages.receipt_recorded", "The receipt was recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    private Task<string> Loaded(CancellationToken cancellationToken) =>
        messages.TranslateAsync("debt_collection.messages.loaded", "Data retrieved successfully.", cancellationToken);
}
