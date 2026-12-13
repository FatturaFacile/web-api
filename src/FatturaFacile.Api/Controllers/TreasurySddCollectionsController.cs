// <copyright file="TreasurySddCollectionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.SddCollections;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The SEPA Direct Debit candidates, advance notices and collection batches, module "treasury" (Laravel "SddCollectionController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/sdd")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasurySddCollectionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Lists the receivables to collect.</summary>
    /// <param name="collectionDate">The collection date.</param>
    /// <param name="scheme">CORE or B2B.</param>
    /// <param name="customerId">The customer to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("candidates", Name = "treasury.sdd.candidates")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SddCandidateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Candidates(
        [FromQuery(Name = "collection_date")] string? collectionDate,
        [FromQuery(Name = "scheme")] string? scheme,
        [FromQuery(Name = "customer_id")] string? customerId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSddCandidatesQuery(collectionDate, scheme, customerId), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "sdd_candidates_retrieved", "SDD candidates", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the advance notices.</summary>
    /// <param name="mandateId">The mandate to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("prenotifications", Name = "treasury.sdd.prenotifications.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SddPreNotificationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Notices([FromQuery(Name = "mandate_id")] string? mandateId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSddPreNotificationsQuery(mandateId), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "sdd_prenotifications_retrieved", "SDD pre-notifications", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gives the advance notice of one debit. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("prenotifications", Name = "treasury.sdd.prenotifications.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SddPreNotificationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Notify([FromBody] JsonElement body, [FromServices] IValidator<SendSddPreNotificationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasurySddPayload.NoticeAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_prenotification_recorded", "Advance notice recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gives the notices still missing for a date. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("prenotifications/generate", Name = "treasury.sdd.prenotifications.generate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SddNoticeRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Generate([FromBody] JsonElement body, [FromServices] IValidator<GenerateSddPreNotificationsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasurySddPayload.NoticeRunAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "sdd_prenotifications_generated", "Advance notices generated", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the batches.</summary>
    /// <param name="status">The status to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("batches", Name = "treasury.sdd.batches.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SddCollectionBatchDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Batches([FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSddBatchesQuery(status), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "sdd_batches_retrieved", "SDD batches", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Prepares a batch. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("batches", Name = "treasury.sdd.batches.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SddCollectionBatchDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSddBatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasurySddPayload.BatchAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_batch_created", "Collection batch created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a batch with its debits.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("batches/{id:guid}", Name = "treasury.sdd.batches.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SddCollectionBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSddBatchQuery(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "sdd_batch_retrieved", "SDD batch", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Builds the pain.008 file. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("batches/{id:guid}/export", Name = "treasury.sdd.batches.export")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SddCollectionBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExportSddBatchCommand(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "sdd_batch_exported", "Collection file exported", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Downloads the pain.008 file.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("batches/{id:guid}/download", Name = "treasury.sdd.batches.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadSddBatchQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers["X-Content-SHA256"] = file.Hash;
        return File(Encoding.UTF8.GetBytes(file.Content), "application/xml", file.FileName);
    }

    /// <summary>Records that the file was sent to the bank. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("batches/{id:guid}/submit", Name = "treasury.sdd.batches.submit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SddCollectionBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SubmitSddBatchCommand(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "sdd_batch_submitted", "Batch marked as submitted", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Cancels a batch that was not sent. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("batches/{id:guid}/cancel", Name = "treasury.sdd.batches.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SddCollectionBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelSddBatchCommand(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "sdd_batch_cancelled", "Batch cancelled", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Books the credit of a batch. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("batches/{id:guid}/settle", Name = "treasury.sdd.batches.settle")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SddCollectionBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Settle(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<SettleSddBatchCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await TreasurySddPayload.SettlementAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "sdd_batch_settled", "Collection booked", cancellationToken).ConfigureAwait(false);
    }

    private async Task<OkObjectResult> OkAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("treasury.messages." + key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
