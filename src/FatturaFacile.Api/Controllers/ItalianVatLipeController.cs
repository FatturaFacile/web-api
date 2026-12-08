// <copyright file="ItalianVatLipeController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ItalianVat;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ItalianVat.Lipe;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The quarterly LIPE communication: generation, schema check, reconciliation with the ledger, signature and transmission.
/// Send an "Idempotency-Key" header to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ItalianVatModule.Route + "/lipe")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ItalianVatLipeController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the communications, newest quarter first; filter with "year".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The communications.</returns>
    [HttpGet("", Name = "italian-vat.lipe.index")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ItalianVatLipeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new ListItalianVatLipeQuery(reader.ReadInt("year"));
        reader.ThrowIfInvalid();
        return Ok(ApiResponse.Success(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Generates the communication of a quarter.</summary>
    /// <param name="body">The year and quarter.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The communication.</returns>
    [HttpPost("", Name = "italian-vat.lipe.generate")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatLipeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Generate([FromBody] JsonElement body, [FromServices] IValidator<GenerateItalianVatLipeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianVatDeclarationPayloads.ReadGenerateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var communication = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("italian_vat.messages.lipe_generated", "LIPE generated", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(communication, message));
    }

    /// <summary>Reads a communication.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The communication.</returns>
    [HttpGet("{id:guid}", Name = "italian-vat.lipe.show")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<ItalianVatLipeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetItalianVatLipeQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Downloads the XML file.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/xml", Name = "italian-vat.lipe.xml")]
    [ModuleAccess(ItalianVatModule.Code)]
    [Produces("application/xml", "application/problem+json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Xml(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadItalianVatLipeXmlQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Reconciles the communication with the current ledger.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The communication.</returns>
    [HttpPost("{id:guid}/reconcile", Name = "italian-vat.lipe.reconcile")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatLipeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Reconcile(Guid id, CancellationToken cancellationToken) =>
        SendAsync(new ReconcileItalianVatLipeCommand(id), "italian_vat.messages.lipe_reconciled", "LIPE reconciled", cancellationToken);

    /// <summary>Attaches and verifies the signature of the file.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The signature and certificate.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The communication.</returns>
    [HttpPost("{id:guid}/signature", Name = "italian-vat.lipe.signature")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatLipeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Signature(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AttachItalianVatLipeSignatureCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianVatDeclarationPayloads.ReadSignatureAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SendAsync(command, "italian_vat.messages.lipe_signed", "LIPE signed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Declares the file ready for transmission.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The communication.</returns>
    [HttpPost("{id:guid}/ready", Name = "italian-vat.lipe.ready")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatLipeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Ready(Guid id, CancellationToken cancellationToken) =>
        SendAsync(new MarkItalianVatLipeReadyCommand(id), "italian_vat.messages.lipe_ready", "LIPE ready for transmission", cancellationToken);

    /// <summary>Records the receipt of the transmission.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The protocol and instant.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The communication.</returns>
    [HttpPost("{id:guid}/transmission", Name = "italian-vat.lipe.transmission")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatLipeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transmission(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordItalianVatLipeTransmissionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianVatDeclarationPayloads.ReadTransmissionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SendAsync(command, "italian_vat.messages.lipe_transmission_recorded", "Transmission recorded", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records the rejection of the file.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The communication.</returns>
    [HttpPost("{id:guid}/rejection", Name = "italian-vat.lipe.rejection")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatLipeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Rejection(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordItalianVatLipeRejectionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianVatDeclarationPayloads.ReadRejectionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SendAsync(command, "italian_vat.messages.lipe_rejection_recorded", "Rejection recorded", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> SendAsync(IRequest<ItalianVatLipeDto> command, string key, string fallback, CancellationToken cancellationToken)
    {
        var communication = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(communication, message));
    }
}
