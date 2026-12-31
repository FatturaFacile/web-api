// <copyright file="OpenApiInvoiceReceiptsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.OpenApiInvoice;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The Italian receipts ("receipt") and e-receipts ("e-receipt").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(OaiRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class OpenApiInvoiceReceiptsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Collection = "receipts/{kind}";
    private const string Item = "receipts/{kind}/{id:guid}";

    /// <summary>Lists the receipts.</summary>
    /// <param name="kind">"receipt" or "e-receipt".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet(Collection, Name = "openapi-invoice.receipts.index")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OaiReceiptDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> List(string kind, CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListOaiReceiptsQuery(
            kind,
            GridRequestReader.Read(Request.Query),
            query.ReadText("type"),
            query.ReadText("status"),
            query.ReadText("fiscal_id"),
            query.ReadText("store_id"),
            query.ReadText("document_number"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("openapi_invoice.messages.listed", "Loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Issues a receipt.</summary>
    /// <param name="kind">"receipt" or "e-receipt".</param>
    /// <param name="body">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the receipt.</returns>
    [HttpPost(Collection, Name = "openapi-invoice.receipts.store")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiReceiptDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create(string kind, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateOaiReceiptCommand(kind, OaiRoutes.Body(body)), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, await WithWindowAsync(result, "receipt_created", "Receipt issued.", cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Mirrors the remote receipts.</summary>
    /// <param name="kind">"receipt" or "e-receipt".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost(Collection + "/sync", Name = "openapi-invoice.receipts.sync")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiMirrorResultDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Sync(string kind, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SyncOaiReceiptsCommand(kind), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.synced", "Synchronised.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows a receipt.</summary>
    /// <param name="kind">"receipt" or "e-receipt".</param>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt.</returns>
    [HttpGet(Item, Name = "openapi-invoice.receipts.show")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<OaiReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(string kind, Guid id, CancellationToken cancellationToken)
    {
        var receipt = await mediator.Send(new GetOaiReceiptQuery(kind, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.loaded", "Loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }

    /// <summary>Reads a receipt again from the service.</summary>
    /// <param name="kind">"receipt" or "e-receipt".</param>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt.</returns>
    [HttpPost(Item + "/refresh", Name = "openapi-invoice.receipts.refresh")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiReceiptDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Refresh(string kind, Guid id, CancellationToken cancellationToken)
    {
        var receipt = await mediator.Send(new RefreshOaiReceiptCommand(kind, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.refreshed", "Refreshed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }

    /// <summary>Returns products of a sale.</summary>
    /// <param name="kind">"receipt" or "e-receipt".</param>
    /// <param name="id">The identifier of the sale.</param>
    /// <param name="body">The products.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sale.</returns>
    [HttpPatch(Item + "/return", Name = "openapi-invoice.receipts.return")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Return(string kind, Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReturnOaiReceiptItemsCommand(kind, id, OaiRoutes.Body(body)), cancellationToken).ConfigureAwait(false);
        return Ok(await WithWindowAsync(result, "receipt_returned", "Return registered.", cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Voids a receipt.</summary>
    /// <param name="kind">"receipt" or "e-receipt".</param>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt.</returns>
    [HttpDelete(Item, Name = "openapi-invoice.receipts.void")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiReceiptDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Void(string kind, Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VoidOaiReceiptCommand(kind, id), cancellationToken).ConfigureAwait(false);
        return Ok(await WithWindowAsync(result, "receipt_voided", "Receipt cancelled.", cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Lists the products of an e-receipt that can still be returned.</summary>
    /// <param name="kind">"e-receipt".</param>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The products.</returns>
    [HttpGet(Item + "/returnable-items", Name = "openapi-invoice.receipts.returnable-items")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<JsonElement>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReturnableItems(string kind, Guid id, CancellationToken cancellationToken)
    {
        var items = await mediator.Send(new GetOaiReturnableItemsQuery(kind, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.listed", "Loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(items, message));
    }

    private async Task<ApiResponse<OaiReceiptDto>> WithWindowAsync(OaiReceiptResultDto result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("openapi_invoice.messages." + key, fallback, cancellationToken).ConfigureAwait(false);
        return ApiResponse.Success(result.Receipt, message, new Dictionary<string, object?>(StringComparer.Ordinal) { ["queue_window"] = result.QueueWindow });
    }
}
