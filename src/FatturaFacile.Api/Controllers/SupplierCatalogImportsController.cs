// <copyright file="SupplierCatalogImportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SupplierCatalogs;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierCatalogs;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The price list imports, module "supplier_catalog".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SupplierCatalogHttp.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierCatalogImportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const long MaxUploadBytes = 100L * 1024 * 1024;

    /// <summary>The imports.</summary>
    /// <param name="status">The status.</param>
    /// <param name="supplierId">The supplier id.</param>
    /// <param name="page">The page number.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("imports", Name = "supplier-catalog.imports.index")]
    [ModuleAccess(SupplierCatalogHttp.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(
        [FromQuery] string? status,
        [FromQuery(Name = "supplier_id")] Guid? supplierId,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListCatalogImportsQuery(status, supplierId, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>One import.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("imports/{id:guid}", Name = "supplier-catalog.imports.show")]
    [ModuleAccess(SupplierCatalogHttp.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetCatalogImportQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Imports a price list.</summary>
    /// <param name="form">The multipart form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [HttpPost("imports", Name = "supplier-catalog.imports.store")]
    [ModuleAccess(SupplierCatalogHttp.Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxUploadBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxUploadBytes)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromForm] ImportForm form, CancellationToken cancellationToken)
    {
        var input = await SupplierCatalogHttp.ReadImportAsync(form, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new StartCatalogImportCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_catalog.messages.import_completed", "Import processed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Imports a METEL discount file.</summary>
    /// <param name="form">The multipart form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [HttpPost("discount-matrices/import-metel", Name = "supplier-catalog.discounts.import-metel")]
    [ModuleAccess(SupplierCatalogHttp.Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxUploadBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxUploadBytes)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ImportMetel([FromForm] ImportForm form, CancellationToken cancellationToken)
    {
        var input = await SupplierCatalogHttp.ReadImportAsync(form, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new ImportMetelDiscountsCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_catalog.messages.discounts_imported", "Discount file processed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes an import.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpDelete("imports/{id:guid}", Name = "supplier-catalog.imports.destroy")]
    [ModuleAccess(SupplierCatalogHttp.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCatalogImportCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_catalog.messages.import_deleted", "Import deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
