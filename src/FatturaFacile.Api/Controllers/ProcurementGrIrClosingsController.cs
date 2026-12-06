// <copyright file="ProcurementGrIrClosingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The month-end closing of GR/IR (goods received not invoiced) of the procurement module: preview of the accrual, the closing
/// run, the history of the closings and the reversal (Laravel "GrIrPeriodClosingController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/grir-closings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementGrIrClosingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the closings, the newest period first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of closings.</returns>
    [HttpGet("", Name = "procurement.grir-closings.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(GrIrClosingHttp.ReadList(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.grir_closings_retrieved", "GR/IR closings retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ProcurementHttp.Envelope(result, message));
    }

    /// <summary>
    /// Previews the closing of a month: the goods received not invoiced at its end. Nothing is written.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview.</returns>
    [HttpGet("preview", Name = "procurement.grir-closings.preview")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<GrIrClosingPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(CancellationToken cancellationToken)
    {
        var preview = await mediator.Send(GrIrClosingHttp.ReadPreview(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.grir_preview_retrieved", "GR/IR closing preview retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>
    /// Closes the GR/IR of a month. A month that is already closed returns its closing with 200. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closing with its lines.</returns>
    [HttpPost("", Name = "procurement.grir-closings.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GrIrClosingRunDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<GrIrClosingRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<RunGrIrClosingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GrIrClosingPayload.Parse(body).EnsureAsync(validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        if (!result.Created)
        {
            var existing = await messages.TranslateAsync("procurement.messages.grir_already_closed", "The period was already closed", cancellationToken).ConfigureAwait(false);
            return Ok(ApiResponse.Success(result.Run, existing));
        }

        var message = await messages.TranslateAsync("procurement.messages.grir_closed", "GR/IR period closed successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("procurement.grir-closings.show", new { id = result.Run.Id, version = "1" }, ApiResponse.Success(result.Run, message));
    }

    /// <summary>
    /// Shows one closing with its lines.
    /// </summary>
    /// <param name="id">The closing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closing with its lines.</returns>
    [HttpGet("{id:guid}", Name = "procurement.grir-closings.show")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<GrIrClosingRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var run = await mediator.Send(new GetGrIrClosingQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.grir_closing_retrieved", "GR/IR closing retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Reverses the accrual of a closing now, or on the given date. The body is optional. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="id">The closing.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="body">The optional JSON body.</param>
    /// <returns>The closing with its lines.</returns>
    [HttpPost("{id:guid}/reverse", Name = "procurement.grir-closings.reverse")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GrIrClosingRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reverse(Guid id, [FromServices] IValidator<ReverseGrIrClosingCommand> validator, CancellationToken cancellationToken, [FromBody] JsonElement? body = null)
    {
        var command = await GrIrClosingReversalPayload.Parse(body).EnsureAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var run = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.grir_reversed", "GR/IR accrual reversed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }
}
