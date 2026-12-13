// <copyright file="TreasurySddMandatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.SddMandates;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The SEPA Direct Debit mandates, module "treasury" (Laravel "SddMandateController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/sdd/mandates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasurySddMandatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Lists the mandates.</summary>
    /// <param name="status">The status to keep.</param>
    /// <param name="scheme">The scheme to keep.</param>
    /// <param name="customerId">The customer to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet(Name = "treasury.sdd.mandates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery(Name = "status")] string? status, [FromQuery(Name = "scheme")] string? scheme, [FromQuery(Name = "customer_id")] string? customerId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSddMandatesQuery(status, scheme, customerId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_mandates_retrieved", "SDD mandates", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Registers a signed mandate. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost(Name = "treasury.sdd.mandates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSddMandateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryFilingPayload.MandateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_mandate_created", "SDD mandate registered", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Expires the stale mandates. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("expire", Name = "treasury.sdd.mandates.expire")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Expire(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExpireSddMandatesCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_mandates_expired", "Stale mandates expired", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows a mandate with its consent log.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}", Name = "treasury.sdd.mandates.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSddMandateQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_mandate_retrieved", "SDD mandate", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Amends a mandate. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("{id:guid}", Name = "treasury.sdd.mandates.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AmendSddMandateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryFilingPayload.AmendmentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_mandate_amended", "SDD mandate amended", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Suspends a mandate. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/suspend", Name = "treasury.sdd.mandates.suspend")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Suspend(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SuspendSddMandateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryFilingPayload.SuspensionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_mandate_suspended", "SDD mandate suspended", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reactivates a suspended mandate. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/reactivate", Name = "treasury.sdd.mandates.reactivate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reactivate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReactivateSddMandateCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_mandate_reactivated", "SDD mandate reactivated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Revokes a mandate. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/revoke", Name = "treasury.sdd.mandates.revoke")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Revoke(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RevokeSddMandateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryFilingPayload.RevocationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_mandate_revoked", "SDD mandate revoked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the signed mandate.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/document", Name = "treasury.sdd.mandates.document.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DownloadDocument(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadSddMandateDocumentQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), "application/octet-stream", file.FileName);
    }

    /// <summary>Attaches the signed mandate. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="document">The signed mandate.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/document", Name = "treasury.sdd.mandates.document.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AttachDocument(Guid id, [FromForm(Name = "document")] IFormFile? document, [FromServices] IValidator<AttachSddMandateDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var command = new AttachSddMandateDocumentCommand { Id = id, Document = await TreasuryFilingPayload.UploadAsync(document, cancellationToken).ConfigureAwait(false) };
        await validator.ValidateAndThrowAsync(command, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_mandate_document_attached", "Mandate document attached", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
