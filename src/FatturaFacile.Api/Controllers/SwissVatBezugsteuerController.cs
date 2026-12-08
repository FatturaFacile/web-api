// <copyright file="SwissVatBezugsteuerController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.SwissVat.Bezugsteuer;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The reverse-charge (Bezugsteuer) entries of the Swiss VAT return (Laravel "BezugsteuerController", module "swiss_vat"): the list
/// needs the read level of the module, the changes the write level. Send an "Idempotency-Key" header to make retries of the writes
/// safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SwissVatModule.Route + "/bezugsteuer")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SwissVatBezugsteuerController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the entries, optionally of one "status" and of invoices between "period_from" and "period_to".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries.</returns>
    [HttpGet("", Name = "swiss-vat.bezugsteuer.index")]
    [ModuleAccess(SwissVatModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SwissVatBezugsteuerDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new ListBezugsteuerQuery(reader.ReadString("status"), reader.ReadDate("period_from"), reader.ReadDate("period_to"));
        reader.ThrowIfInvalid();
        var rows = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows));
    }

    /// <summary>
    /// Creates a reverse-charge entry by hand; it is confirmed at once.
    /// </summary>
    /// <param name="body">The supplier, invoice and amount.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    [HttpPost("", Name = "swiss-vat.bezugsteuer.store")]
    [ModuleAccess(SwissVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SwissVatBezugsteuerDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateBezugsteuerEntryCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BezugsteuerPayload.Parse(body).ToCommandAsync(validator, cancellationToken).ConfigureAwait(false);
        var entry = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_vat.messages.bezugsteuer_created", "Reverse-charge entry created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(entry, message));
    }

    /// <summary>
    /// Looks for reverse-charge services among the supplier invoices of a period and returns the entries it found.
    /// </summary>
    /// <param name="body">The "period_from" and "period_to".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new entries.</returns>
    [HttpPost("detect", Name = "swiss-vat.bezugsteuer.detect")]
    [ModuleAccess(SwissVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SwissVatBezugsteuerDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Detect([FromBody] JsonElement body, [FromServices] IValidator<DetectBezugsteuerCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DetectBezugsteuerPayload.Parse(body).ToCommandAsync(validator, cancellationToken).ConfigureAwait(false);
        var found = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_vat.messages.bezugsteuer_detected", "Reverse-charge detection completed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(found, message));
    }

    /// <summary>
    /// Confirms an entry, so that it counts in the return.
    /// </summary>
    /// <param name="id">The entry identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    [HttpPost("{id:guid}/confirm", Name = "swiss-vat.bezugsteuer.confirm")]
    [ModuleAccess(SwissVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SwissVatBezugsteuerDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken cancellationToken)
    {
        var entry = await mediator.Send(new ConfirmBezugsteuerEntryCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_vat.messages.bezugsteuer_confirmed", "Reverse-charge entry confirmed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(entry, message));
    }

    /// <summary>
    /// Excludes an entry from the return.
    /// </summary>
    /// <param name="id">The entry identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    [HttpPost("{id:guid}/exclude", Name = "swiss-vat.bezugsteuer.exclude")]
    [ModuleAccess(SwissVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SwissVatBezugsteuerDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Exclude(Guid id, CancellationToken cancellationToken)
    {
        var entry = await mediator.Send(new ExcludeBezugsteuerEntryCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_vat.messages.bezugsteuer_excluded", "Reverse-charge entry excluded successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(entry, message));
    }
}
