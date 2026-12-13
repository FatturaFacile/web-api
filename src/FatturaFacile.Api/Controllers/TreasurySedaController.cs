// <copyright file="TreasurySedaController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.Seda;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The SEDA mandate alignment, module "treasury" (Laravel "SddMandateController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/sdd")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasurySedaController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Creates the SEDA request of a mandate. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("mandates/{id:guid}/seda", Name = "treasury.sdd.mandates.seda")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SedaMessageDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Align(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RequestSedaAlignmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasurySddPayload.SedaAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_seda_requested", "SEDA request created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Lists the SEDA messages.</summary>
    /// <param name="mandateId">The mandate to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("seda-messages", Name = "treasury.sdd.seda-messages.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SedaMessageDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery(Name = "mandate_id")] string? mandateId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSedaMessagesQuery(mandateId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_seda_messages_retrieved", "SEDA messages", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the XML of a message.</summary>
    /// <param name="id">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("seda-messages/{id:guid}/download", Name = "treasury.sdd.seda-messages.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadSedaMessageQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(Encoding.UTF8.GetBytes(file.Content), "application/xml", file.FileName);
    }

    /// <summary>
    /// Imports an acceptance report (multipart field "file") or records one answer (JSON or form fields "message_id", "accepted",
    /// "code"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("seda-responses", Name = "treasury.sdd.seda-responses")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("application/json", "multipart/form-data")]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [ProducesResponseType<ApiResponse<SedaImportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Respond([FromServices] IValidator<ImportSedaResponseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasurySddPayload.SedaResponseAsync(HttpContext.Request, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_seda_imported", "SEDA responses imported", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>((object?)result.Import ?? result.Message, message));
    }
}
