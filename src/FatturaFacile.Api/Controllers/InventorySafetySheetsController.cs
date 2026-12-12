// <copyright file="InventorySafetySheetsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The safety data sheets of the products of the active tenant (Laravel "SafetyDataSheetController", module "inventory"): one sheet per
/// product and language, with numbered PDF revisions.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/safety-sheets")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventorySafetySheetsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the safety data sheets by title with their current revision, optionally those of one product ("product_id").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sheets.</returns>
    [HttpGet("", Name = "inventory.safety-sheets.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SafetyDataSheetDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var (product, productRequested) = InventoryQuery.Uuid(Request.Query, "product_id");
        var sheets = await mediator.Send(new ListSafetyDataSheetsQuery(product, productRequested), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.safety_sheets.listed", "Safety data sheets retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(sheets, message));
    }

    /// <summary>
    /// Creates the safety data sheet of a product in one language (one per product and language); its file arrives as a first revision.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The product, language and title.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sheet.</returns>
    [HttpPost("", Name = "inventory.safety-sheets.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SafetyDataSheetDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSafetyDataSheetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(SafetySheetPayload.Create(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var sheet = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.safety_sheets.created", "Safety data sheet created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(sheet, message));
    }

    /// <summary>
    /// Lists the revisions of a sheet, the latest first.
    /// </summary>
    /// <param name="id">The sheet.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revisions.</returns>
    [HttpGet("{id:guid}/versions", Name = "inventory.safety-sheets.versions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SafetyDataSheetVersionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Versions(Guid id, CancellationToken cancellationToken)
    {
        var versions = await mediator.Send(new ListSafetyDataSheetVersionsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.safety_sheets.versions_listed", "Safety data sheet revisions retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(versions, message));
    }

    /// <summary>
    /// Uploads a revision (multipart: "file" as a PDF of at most 20 MB, "revision_date", "hazard_classes[]", and optionally
    /// "signal_word" and "notes"); it becomes the current one and the earlier ones stay available. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="id">The sheet.</param>
    /// <param name="upload">The uploaded PDF.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revision.</returns>
    [HttpPost("{id:guid}/versions", Name = "inventory.safety-sheets.versions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<SafetyDataSheetVersionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> AddVersion(Guid id, [FromForm(Name = "file")] IFormFile? upload, [FromServices] IValidator<AddSafetyDataSheetVersionCommand> validator, CancellationToken cancellationToken)
    {
        var file = await SafetySheetPayload.ReadFileAsync(upload, cancellationToken).ConfigureAwait(false);
        var form = SafetySheetPayload.ToJson(await Request.ReadFormAsync(cancellationToken).ConfigureAwait(false));
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(SafetySheetPayload.AddVersion(form, reader, id, file), validator, cancellationToken).ConfigureAwait(false);
        var version = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.safety_sheets.version_added", "Safety data sheet revision uploaded successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(version, message));
    }

    /// <summary>
    /// Downloads the PDF of a revision.
    /// </summary>
    /// <param name="versionId">The revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("versions/{versionId:guid}/file", Name = "inventory.safety-sheets.versions.file")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid versionId, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadSafetyDataSheetVersionQuery(versionId), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>
    /// Lists what was sent with a delivery note: one record per sheet revision with its status ("sent", "skipped" or "failed").
    /// </summary>
    /// <param name="deliveryNoteId">The delivery note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delivery records.</returns>
    [HttpGet("deliveries/{deliveryNoteId:guid}", Name = "inventory.safety-sheets.deliveries")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SafetyDataSheetDeliveryDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Deliveries(Guid deliveryNoteId, CancellationToken cancellationToken)
    {
        var deliveries = await mediator.Send(new ListSafetySheetDeliveriesQuery(deliveryNoteId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.safety_sheets.deliveries_listed", "Safety data sheet deliveries retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(deliveries, message));
    }

    /// <summary>
    /// Sends the current sheets of the products on a delivery note that did not go out with it yet; the revisions already sent are
    /// skipped. The answer tells how many went out and the status: "sent", "nothing_to_send", "skipped" (the customer has no e-mail
    /// address) or "failed". Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="deliveryNoteId">The delivery note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("deliveries/{deliveryNoteId:guid}/send", Name = "inventory.safety-sheets.deliveries.send")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SafetySheetSendResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SendDeliverySheets(Guid deliveryNoteId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SendSafetySheetsCommand(deliveryNoteId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.safety_sheets.delivery_sent", "Safety data sheets processed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
