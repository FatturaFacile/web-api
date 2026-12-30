// <copyright file="BulkOperationImportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BulkOperations;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.BulkOperations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The entity catalog, the templates and the import wizard.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(BulkOperationRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BulkOperationImportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const long MaxUploadBytes = 11 * 1024 * 1024;

    /// <summary>Lists the entities of the bulk engine.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entities and the engine options.</returns>
    [HttpGet("entities", Name = "listBulkEntities")]
    [ModuleAccess(BulkOperationRoutes.Module)]
    [ProducesResponseType<ApiResponse<BulkCatalogDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEntities(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBulkCatalogQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bulk_operations.messages.entities_loaded", "Bulk entities loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the import template of an entity.</summary>
    /// <param name="entity">The entity key.</param>
    /// <param name="format">"csv" or "xlsx".</param>
    /// <param name="delimiter">The CSV delimiter.</param>
    /// <param name="bom">Whether a CSV starts with a byte order mark.</param>
    /// <param name="locale">The language of the headers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("entities/{entity}/template", Name = "downloadBulkTemplate")]
    [ModuleAccess(BulkOperationRoutes.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadTemplate(
        string entity,
        [FromQuery] string? format,
        [FromQuery] string? delimiter,
        [FromQuery] string? bom,
        [FromQuery] string? locale,
        CancellationToken cancellationToken)
    {
        var withBom = bom is not ("0" or "false");
        var file = await mediator.Send(new GetBulkTemplateQuery(entity, format, delimiter, withBom, locale), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Uploads a file and suggests the column mapping.</summary>
    /// <param name="entity">The entity key.</param>
    /// <param name="file">The CSV or XLSX file.</param>
    /// <param name="delimiter">The delimiter.</param>
    /// <param name="encoding">The encoding.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new import.</returns>
    [HttpPost("imports", Name = "createBulkImport")]
    [ModuleAccess(BulkOperationRoutes.Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxUploadBytes)]
    [ProducesResponseType<ApiResponse<BulkImportDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> CreateImport(
        [FromForm] string? entity,
        IFormFile? file,
        [FromForm] string? delimiter,
        [FromForm] string? encoding,
        CancellationToken cancellationToken)
    {
        byte[]? content = null;
        if (file is not null)
        {
            var buffer = new MemoryStream();
            await using (buffer.ConfigureAwait(false))
            {
                await file.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
                content = buffer.ToArray();
            }
        }

        // A tab arrives as an escape sequence from some forms.
        var separator = string.Equals(delimiter, "\\t", StringComparison.Ordinal) ? "\t" : delimiter;
        var command = new CreateBulkImportCommand(entity, file?.FileName, content, string.IsNullOrEmpty(separator) ? null : separator, string.IsNullOrEmpty(encoding) ? null : encoding);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bulk_operations.messages.import_uploaded", "File uploaded and analysed.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Previews an import, or runs a full dry-run.</summary>
    /// <param name="id">The import.</param>
    /// <param name="input">The options.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview.</returns>
    [HttpPost("imports/{id:guid}/preview", Name = "previewBulkImport")]
    [ModuleAccess(BulkOperationRoutes.Module)]
    [ProducesResponseType<ApiResponse<BulkPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<BulkPreviewDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Preview(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] BulkImportInput? input,
        CancellationToken cancellationToken)
    {
        var options = input ?? new BulkImportInput();
        var result = await mediator.Send(new PreviewBulkImportCommand(id, options), cancellationToken).ConfigureAwait(false);
        var message = options.FullDryRun
            ? await messages.TranslateAsync("bulk_operations.messages.dry_run_started", "Dry-run started.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("bulk_operations.messages.preview_ready", "Preview ready.", cancellationToken).ConfigureAwait(false);
        return options.FullDryRun
            ? StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(result, message))
            : Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Imports the file.</summary>
    /// <param name="id">The import.</param>
    /// <param name="input">The options.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The finished operation.</returns>
    [HttpPost("imports/{id:guid}/start", Name = "startBulkImport")]
    [ModuleAccess(BulkOperationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BulkOperationDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Start(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] BulkImportInput? input,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new StartBulkImportCommand(id, input ?? new BulkImportInput()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bulk_operations.messages.import_started", "Import started.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(result, message));
    }
}
