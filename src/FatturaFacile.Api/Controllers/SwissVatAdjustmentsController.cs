// <copyright file="SwissVatAdjustmentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SwissVat;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SwissVat.Adjustments;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The input tax adjustments of the Swiss VAT return (Laravel "InputTaxAdjustmentController", module "swiss_vat"): the list needs
/// the read level of the module, the changes the write level. A draft can be changed, deleted and approved; an approved
/// adjustment is frozen (422). Send an "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SwissVatModule.Route + "/adjustments")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SwissVatAdjustmentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the adjustments, optionally of one "year" and one "status".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The adjustments.</returns>
    [HttpGet("", Name = "swiss-vat.adjustments.index")]
    [ModuleAccess(SwissVatModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SwissVatAdjustmentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new ListInputTaxAdjustmentsQuery(reader.ReadInt("year"), reader.ReadString("status"));
        reader.ThrowIfInvalid();
        var rows = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows));
    }

    /// <summary>
    /// Creates an adjustment; the amount is worked out from the original cost and VAT rate when it is not sent.
    /// </summary>
    /// <param name="body">The "adjustment_type", "effective_date" and "description" and the optional fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The adjustment.</returns>
    [HttpPost("", Name = "swiss-vat.adjustments.store")]
    [ModuleAccess(SwissVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SwissVatAdjustmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveInputTaxAdjustmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await InputTaxAdjustmentPayload.Parse(body).ToCommandAsync(id: null, validator, cancellationToken).ConfigureAwait(false);
        var adjustment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_vat.messages.adjustment_created", "Input tax adjustment created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(adjustment, message));
    }

    /// <summary>
    /// Updates the supplied fields of a draft adjustment.
    /// </summary>
    /// <param name="id">The adjustment identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The adjustment.</returns>
    [HttpPut("{id:guid}", Name = "swiss-vat.adjustments.update")]
    [ModuleAccess(SwissVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SwissVatAdjustmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveInputTaxAdjustmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await InputTaxAdjustmentPayload.Parse(body).ToCommandAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var adjustment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_vat.messages.adjustment_updated", "Input tax adjustment updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(adjustment, message));
    }

    /// <summary>
    /// Deletes a draft adjustment.
    /// </summary>
    /// <param name="id">The adjustment identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "swiss-vat.adjustments.destroy")]
    [ModuleAccess(SwissVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteInputTaxAdjustmentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_vat.messages.adjustment_deleted", "Input tax adjustment deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Approves a draft adjustment, which freezes it.
    /// </summary>
    /// <param name="id">The adjustment identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The adjustment.</returns>
    [HttpPost("{id:guid}/approve", Name = "swiss-vat.adjustments.approve")]
    [ModuleAccess(SwissVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SwissVatAdjustmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var adjustment = await mediator.Send(new ApproveInputTaxAdjustmentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_vat.messages.adjustment_approved", "Input tax adjustment approved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(adjustment, message));
    }
}
