// <copyright file="DocumentTrustPackagesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DocumentTrust;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The preservation packages: they are opened, filled, closed and sealed, exported and checked.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/document-trust/preservation-packages")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DocumentTrustPackagesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "document_trust";

    /// <summary>Lists the packages, newest first, with their latest integrity check; document_class and status (open or closed) narrow the list and per_page runs from 1 to 100. The reading is written in the access log.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "document-trust.preservation-packages.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PreservationPackageDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListPreservationPackagesQuery(GridRequestReader.Read(Request.Query), query.ReadText("document_class"), query.ReadText("status"), RemoteAddress());
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("document_trust.message.packages_listed", "Preservation packages retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Opens an empty package. The body needs document_class and name, and may carry period_from and period_to (Y-m-d). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "document-trust.preservation-packages.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PreservationPackageDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreatePreservationPackageCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DocumentTrustPayload.CreatePackageAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.package_created", "Preservation package created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads a package with its documents and its latest integrity check. The reading is written in the access log.</summary>
    /// <param name="id">The package.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "document-trust.preservation-packages.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PreservationPackageDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPreservationPackageQuery(id, RemoteAddress()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.package_retrieved", "Preservation package retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes an open package with its documents; a closed package or one under legal hold answers 409.</summary>
    /// <param name="id">The package.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "document-trust.preservation-packages.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePreservationPackageCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.package_deleted", "Preservation package deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Closes an open package: the manifest is written and sealed with its SHA-256 and the retention starts. An empty package answers 422 and a closed one 409.</summary>
    /// <param name="id">The package.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/close", Name = "document-trust.preservation-packages.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PreservationPackageDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ClosePreservationPackageCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.package_closed", "Preservation package closed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads a closed package as a ZIP archive (manifest.json, package.sha256 and the files) after an integrity check; a package that is not intact answers 409.</summary>
    /// <param name="id">The package.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The archive.</returns>
    [HttpGet("{id:guid}/export", Name = "document-trust.preservation-packages.export")]
    [ModuleAccess(Module)]
    [Produces("application/zip", "application/json")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Export(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportPreservationPackageQuery(id, RemoteAddress()), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Adds the current file of a document of the document manager to an open package of the class dms_document. The body needs source_id and may carry document_date (Y-m-d), document_number, counterpart_name and counterpart_vat_number. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The package.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/items", Name = "document-trust.preservation-packages.items.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PreservationItemDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddItem(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddPreservationItemCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DocumentTrustPayload.AddItemAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.item_added", "File added to the package.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Removes a document from an open package.</summary>
    /// <param name="id">The package.</param>
    /// <param name="itemId">The document of the package.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}/items/{itemId:guid}", Name = "document-trust.preservation-packages.items.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RemoveItem(Guid id, Guid itemId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RemovePreservationItemCommand(id, itemId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.item_removed", "File removed from the package.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Checks a closed package: the manifest against its hash and every file against the hash sealed at closing. A failed check is a 200 with result failed.</summary>
    /// <param name="id">The package.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/verify", Name = "document-trust.preservation-packages.verify")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PreservationVerificationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Verify(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VerifyPreservationPackageCommand(id, RemoteAddress()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.package_verified", "Preservation package verified.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private string? RemoteAddress() => HttpContext.Connection.RemoteIpAddress?.ToString();
}
