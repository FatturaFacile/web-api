// <copyright file="WithholdingRecipientsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.WithholdingRecipients;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.WithholdingRecipients;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The recipients of commissions, royalties and special compensations (Laravel "RecipientController", module "withholding_recipients").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/withholding-recipients")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WithholdingRecipientsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "withholding_recipients";

    /// <summary>The regimes, CU causals and statutory parameters.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("lookups", Name = "withholding-recipients.lookups")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<WithholdingLookupsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Lookups(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWithholdingLookupsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the recipients by name.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("recipients", Name = "withholding-recipients.recipients.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RecipientDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRecipientsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await result.ToWithholdingResponseAsync(messages, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Registers a recipient. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("recipients", Name = "withholding-recipients.recipients.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecipientDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveRecipientCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WithholdingRecipientPayload.RecipientAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a recipient with its declarations and INL communications.</summary>
    /// <param name="id">The recipient.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("recipients/{id:guid}", Name = "withholding-recipients.recipients.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RecipientDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRecipientQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a recipient; a field that is not sent keeps its value.</summary>
    /// <param name="id">The recipient.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("recipients/{id:guid}", Name = "withholding-recipients.recipients.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecipientDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveRecipientCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WithholdingRecipientPayload.RecipientAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a recipient without posted compensations.</summary>
    /// <param name="id">The recipient.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("recipients/{id:guid}", Name = "withholding-recipients.recipients.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRecipientCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("deleted", "Item deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>The progress of a recipient against the statutory limits; "meta.year" is the year.</summary>
    /// <param name="id">The recipient.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("recipients/{id:guid}/thresholds", Name = "withholding-recipients.recipients.thresholds")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<Application.WithholdingRecipients.Calculation.CompensationThreshold>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Thresholds(Guid id, CancellationToken cancellationToken)
    {
        var year = new QueryReader(Request.Query).ReadInt("year");
        var result = await mediator.Send(new GetRecipientThresholdsQuery(id, year), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["year"] = result.Year };
        return Ok(ApiResponse.Success(result.Thresholds, message, meta));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("withholdingRecipients.message." + key, fallback, cancellationToken);
}
