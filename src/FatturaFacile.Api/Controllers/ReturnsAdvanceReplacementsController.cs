// <copyright file="ReturnsAdvanceReplacementsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Returns.AdvanceReplacements;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The advance replacements (cross-shipping) of the returns module (Laravel "AdvanceReplacementController"): shipping a replacement
/// before the defective unit is back, receiving the defective unit, and invoicing the penalty of a unit that did not come back.
/// Send an "Idempotency-Key" header on the changes to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ReturnsModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReturnsAdvanceReplacementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the advance replacements as a grid page, the latest shipment first.</summary>
    /// <param name="filters">The optional filter: status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of advance replacements, or the distinct values of a column.</returns>
    [HttpGet("advance-replacements", Name = "returns.advance-replacements.index")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AdvanceReplacementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> Index([FromQuery] AdvanceReplacementFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>Ships a replacement unit in advance and opens the commitment to get the defective unit back.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The advance replacement that was shipped.</returns>
    [HttpPost("advance-replacements", Name = "returns.advance-replacements.store")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AdvanceReplacementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateAdvanceReplacementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AdvanceReplacementPayload.NewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var created = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.advance_replacement_created", "The advance replacement was created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(created, message));
    }

    /// <summary>Records that the defective unit came back, which closes the commitment without penalty.</summary>
    /// <param name="id">The advance replacement.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated advance replacement.</returns>
    [HttpPost("advance-replacements/{id:guid}/receive-defective", Name = "returns.advance-replacements.receive-defective")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AdvanceReplacementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReceiveDefective(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReceiveDefectiveCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AdvanceReplacementPayload.ReceiveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var replacement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.advance_replacement_received", "The defective unit was received.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(replacement, message));
    }

    /// <summary>Invoices the penalty of an overdue advance replacement; only an approver of the returns can.</summary>
    /// <param name="id">The advance replacement.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated advance replacement.</returns>
    [HttpPost("advance-replacements/{id:guid}/bill-overdue", Name = "returns.advance-replacements.bill-overdue")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AdvanceReplacementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BillOverdue(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<BillOverdueCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AdvanceReplacementPayload.BillAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var replacement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.advance_replacement_billed", "The penalty of the advance replacement was invoiced.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(replacement, message));
    }

    /// <summary>Invoices the penalty of every advance replacement whose defective unit is late.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>How many penalties were invoiced.</returns>
    [HttpPost("advance-replacements/scan-overdue", Name = "returns.advance-replacements.scan-overdue")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScanOverdueResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ScanOverdue(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ScanOverdueCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.advance_replacement_scanned", "The overdue advance replacements were scanned.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> ListAsync(AdvanceReplacementFilterQuery filters, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListAdvanceReplacementsQuery(GridRequestReader.Read(Request.Query), filters.Status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("returns.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
