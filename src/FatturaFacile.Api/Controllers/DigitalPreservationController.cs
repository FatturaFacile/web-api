// <copyright file="DigitalPreservationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DigitalPreservation;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DigitalPreservation;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The digital preservation batches: documents are collected, sealed into a chained archive package, checked and handed to a conservator.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/preservation")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DigitalPreservationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "digital_preservation";

    /// <summary>Lists the access log of the archive, newest first, narrowed by action and batch_id; per_page runs from 1 to 100 (50 by default).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("audit-logs", Name = "digital-preservation.audit-logs.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PreservationAccessLogDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AuditLogs(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListPreservationAuditLogsQuery(GridRequestReader.Read(Request.Query, defaultPerPage: 50), query.ReadText("action"), query.ReadGuid("batch_id"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("digital_preservation.message.audit_logs_listed", "Audit log retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Lists the batches, newest first; status, jurisdiction, document_category and search (in the batch number) narrow the list and per_page runs from 1 to 100 (25 by default).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("batches", Name = "digital-preservation.batches.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PreservationBatchDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListPreservationBatchesQuery(
            GridRequestReader.Read(Request.Query),
            query.ReadText("status"),
            query.ReadText("jurisdiction"),
            query.ReadText("document_category"),
            query.ReadText("search"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("digital_preservation.message.batches_listed", "Preservation batches retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Opens a batch: the active documents of the document manager created in the period are copied into a new preservation package. The body needs document_category (dms_document) and period_from and period_to (Y-m-d), and may carry jurisdiction (it or ch; the country of the company by default). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("batches", Name = "digital-preservation.batches.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PreservationBatchDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreatePreservationBatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DigitalPreservationPayload.CreateBatchAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.batch_created", "Preservation batch created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads a batch with its documents. The reading is written in the access log.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("batches/{id:guid}", Name = "digital-preservation.batches.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PreservationBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPreservationBatchQuery(id, RemoteAddress()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.batch_retrieved", "Preservation batch retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Hands a sealed batch to the external conservator (owners and administrators). A batch that is not sealed, or was dispatched already, answers 409. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("batches/{id:guid}/dispatch", Name = "digital-preservation.batches.dispatch")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PreservationBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Dispatch(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DispatchPreservationBatchCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.batch_dispatched", "Preservation batch handed to the conservator.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads a sealed batch as its distribution package (PDD), a ZIP archive, after an integrity check; a batch that is not intact answers 409.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The archive.</returns>
    [HttpGet("batches/{id:guid}/export-pdd", Name = "digital-preservation.batches.export")]
    [ModuleAccess(Module)]
    [Produces("application/zip", "application/json")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ExportPdd(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportPreservationBatchQuery(id, RemoteAddress()), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Reads the GeBueV manifest of a sealed batch kept under the Swiss regime; a batch of another regime answers 422.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("batches/{id:guid}/gebuev-manifest", Name = "digital-preservation.batches.gebuev-manifest")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<GebuevManifestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GebuevManifest(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGebuevManifestQuery(id, RemoteAddress()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.manifest_retrieved", "GeBueV manifest retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads the integrity audit report of a sealed batch: the sealed hashes, the chain and the recorded checks, without reading the files again.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("batches/{id:guid}/integrity-audit-report", Name = "digital-preservation.batches.audit-report")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntegrityAuditReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AuditReport(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetIntegrityAuditReportQuery(id, RemoteAddress()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.audit_report_retrieved", "Integrity audit report retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the periodic checks of a batch, newest first.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("batches/{id:guid}/periodic-checks", Name = "digital-preservation.batches.checks.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PreservationPeriodicCheckDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Checks(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPeriodicChecksQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.checks_listed", "Periodic checks retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Runs a periodic integrity check of a sealed batch and keeps its outcome (owners and administrators). A failed check is a 201 with passed false. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("batches/{id:guid}/periodic-checks", Name = "digital-preservation.batches.checks.run")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PreservationPeriodicCheckDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RunChecks(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RunPeriodicCheckCommand(id, RemoteAddress()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.check_run", "Periodic check recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Seals a draft batch (owners and administrators): the package is closed (manifest, retention, time stamp), the files are hashed into a Merkle root and the batch is chained to the previous one. A batch that is not a draft answers 409 and an empty one 422.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("batches/{id:guid}/seal", Name = "digital-preservation.batches.seal")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PreservationBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Seal(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SealPreservationBatchCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.batch_sealed", "Preservation batch sealed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Checks a sealed batch: its manifest, its files and its Merkle root. A failed check is a 200 with result failed.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("batches/{id:guid}/verify", Name = "digital-preservation.batches.verify")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PreservationBatchVerificationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Verify(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VerifyPreservationBatchCommand(id, RemoteAddress()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.batch_verified", "Preservation batch verified.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private string? RemoteAddress() => HttpContext.Connection.RemoteIpAddress?.ToString();
}
