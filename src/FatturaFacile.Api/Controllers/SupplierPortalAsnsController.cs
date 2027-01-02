// <copyright file="SupplierPortalAsnsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The incoming shipping notices for the buyers and the warehouse.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-portal/asns")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierPortalAsnsController(ISender mediator) : ControllerBase
{
    private const string Warehouse = "inventory";

    /// <summary>Lists the incoming notices.</summary>
    /// <param name="status">The status filter.</param>
    /// <param name="supplierId">The supplier filter.</param>
    /// <param name="purchaseOrderId">The order filter.</param>
    /// <param name="ddt">Part of the delivery note number.</param>
    /// <param name="sscc">A logistic unit code.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of notices.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The query string filters.")]
    [HttpGet(Name = "supplier-portal.asns.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery] string? status,
        [FromQuery(Name = "supplier_id")] Guid? supplierId,
        [FromQuery(Name = "purchase_order_id")] Guid? purchaseOrderId,
        [FromQuery] string? ddt,
        [FromQuery] string? sscc,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListAsnsQuery(status, supplierId, purchaseOrderId, ddt, sscc, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>Finds a notice by SSCC, notice number or delivery note number.</summary>
    /// <param name="code">The code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receiving data.</returns>
    [HttpGet("lookup", Name = "supplier-portal.asns.lookup")]
    [ModuleAccess(Warehouse)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Lookup([FromQuery] string? code, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new LookupAsnQuery(code), cancellationToken).ConfigureAwait(false)));

    /// <summary>Reads a notice.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice as it now is.</returns>
    [HttpGet("{id:guid}", Name = "supplier-portal.asns.show")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetAsnQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Reads the receiving data of a notice or of one of its units.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="sscc">The only unit wanted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receiving data.</returns>
    [HttpGet("{id:guid}/receiving", Name = "supplier-portal.asns.receiving")]
    [ModuleAccess(Warehouse)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Receiving(Guid id, [FromQuery] string? sscc, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetAsnReceivingQuery(id, sscc), cancellationToken).ConfigureAwait(false)));

    /// <summary>Starts receiving a notice.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice as it now is.</returns>
    [HttpPost("{id:guid}/start-receiving", Name = "supplier-portal.asns.start-receiving")]
    [ModuleAccess(Warehouse, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StartReceiving(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new StartAsnReceivingCommand(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Books a posted goods receipt on a notice.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="input">The receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice as it now is.</returns>
    [HttpPost("{id:guid}/receipts", Name = "supplier-portal.asns.receipts")]
    [ModuleAccess(Warehouse, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receipt(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] AsnReceiptInput? input, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new LinkAsnReceiptCommand(id, input?.PurchaseReceiptId), cancellationToken).ConfigureAwait(false)));

    /// <summary>Downloads the packing list.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("{id:guid}/packing-list", Name = "supplier-portal.asns.packing-list")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> PackingList(Guid id, CancellationToken cancellationToken) => DownloadAsync(new DownloadAsnDocumentQuery(id, Labels: false, Sscc: null), cancellationToken);

    /// <summary>Downloads the SSCC labels.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="sscc">The only unit to print.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("{id:guid}/sscc-labels", Name = "supplier-portal.asns.sscc-labels")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Labels(Guid id, [FromQuery] string? sscc, CancellationToken cancellationToken) => DownloadAsync(new DownloadAsnDocumentQuery(id, Labels: true, sscc), cancellationToken);

    private async Task<IActionResult> DownloadAsync(DownloadAsnDocumentQuery query, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
