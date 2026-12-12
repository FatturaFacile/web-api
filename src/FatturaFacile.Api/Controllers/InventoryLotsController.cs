// <copyright file="InventoryLotsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Lots;
using FatturaFacile.Application.Inventory.Traceability;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The stock lots of the active tenant (Laravel "StockLotController", module "inventory"): batches with expiry, quarantine,
/// genealogy and certification references.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/lots")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryLotsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the lots, those that expire first at the top. Filters: "stock_item_id", "supplier_id", "lot_level", "is_quarantined",
    /// "compliance_status" ("expired" also finds the released lots past their expiry), "expiring_within_days" and "search".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of lots, or the bare values of a values request.</returns>
    [HttpGet("", Name = "inventory.lots.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<StockLotDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var (item, itemRequested) = InventoryQuery.Uuid(Request.Query, "stock_item_id");
        var (supplier, supplierRequested) = InventoryQuery.Uuid(Request.Query, "supplier_id");
        var query = new ListStockLotsQuery(
            GridRequestReader.Read(Request.Query),
            item,
            itemRequested,
            supplier,
            supplierRequested,
            InventoryQuery.Text(Request.Query, "lot_level"),
            InventoryQuery.Boolean(Request.Query, "is_quarantined"),
            InventoryQuery.Text(Request.Query, "compliance_status"),
            InventoryQuery.WholeNumber(Request.Query, "expiring_within_days"),
            InventoryQuery.Text(Request.Query, "search"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.lots.listed", "Lots retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a lot. Its expiration date and removal alert date default from the shelf life of the item. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The fields of the new lot.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting lot.</returns>
    [HttpPost("", Name = "inventory.lots.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockLotDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateStockLotCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(StockLotPayload.Create(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var lot = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.lots.created", "Lot created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(lot, message));
    }

    /// <summary>
    /// Lists the stock by batch: the quantity of every lot that has stock, per warehouse. Filters: "stock_item_id",
    /// "warehouse_id" and "certification_reference".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    [HttpGet("stock", Name = "inventory.lots.stock")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LotStockRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Stock(CancellationToken cancellationToken)
    {
        var (item, itemRequested) = InventoryQuery.Uuid(Request.Query, "stock_item_id");
        var (warehouse, warehouseRequested) = InventoryQuery.Uuid(Request.Query, "warehouse_id");
        var query = new ListLotStockQuery(item, itemRequested, warehouse, warehouseRequested, InventoryQuery.Text(Request.Query, "certification_reference"));
        var rows = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.lots.stock_listed", "Stock by batch retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows, message));
    }

    /// <summary>
    /// Reads a lot with its item, supplier, stock per bin and serial numbers.
    /// </summary>
    /// <param name="id">The lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting lot.</returns>
    [HttpGet("{id:guid}", Name = "inventory.lots.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<StockLotDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var lot = await mediator.Send(new GetStockLotQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.lots.retrieved", "Lot retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(lot, message));
    }

    /// <summary>
    /// Changes a lot: only the fields that are sent change, and the item of a lot never changes.
    /// </summary>
    /// <param name="id">The lot.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting lot.</returns>
    [HttpPatch("{id:guid}", Name = "inventory.lots.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockLotDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateStockLotCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(StockLotPayload.Update(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var lot = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.lots.updated", "Lot updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(lot, message));
    }

    /// <summary>
    /// Records that a lot was made from a component lot. A link that would make a lot its own ancestor is refused. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The lot that was made.</param>
    /// <param name="body">The component and the quantity consumed.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link.</returns>
    [HttpPost("{id:guid}/components", Name = "inventory.lots.components.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockLotLinkDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddComponent(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddStockLotComponentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(StockLotPayload.Component(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var link = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.lots.component_added", "Component lot recorded successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(link, message));
    }

    /// <summary>
    /// Puts a lot in quarantine (or blocks it) and does the same to its serial numbers in stock; "cascade_downstream" restricts the
    /// lots made from it too. Needs the "inventory.lots.block" permission. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The lot.</param>
    /// <param name="body">The optional reason, status and cascade flag.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting lot.</returns>
    [HttpPost("{id:guid}/quarantine", Name = "inventory.lots.quarantine")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockLotDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Quarantine(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<QuarantineStockLotCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(StockLotPayload.Quarantine(body ?? default, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var lot = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.lots.quarantined", "Lot quarantined successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(lot, message));
    }

    /// <summary>
    /// The one-click precautionary block of a lot (by default "blocked") with a required reason. Needs the "inventory.lots.block"
    /// permission. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The lot.</param>
    /// <param name="body">The reason, the optional status and the cascade flag.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting lot.</returns>
    [HttpPost("{id:guid}/block", Name = "inventory.lots.block")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockLotDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Block(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<BlockStockLotCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(StockLotPayload.Block(body ?? default, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var lot = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.lots.blocked", "Lot blocked successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(lot, message));
    }

    /// <summary>
    /// Releases a lot from quarantine or block, with its restricted serial numbers (and, with "cascade_downstream", the lots made
    /// from it). Needs the "inventory.lots.block" permission. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The lot.</param>
    /// <param name="body">The optional reason and cascade flag.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting lot.</returns>
    [HttpPost("{id:guid}/release", Name = "inventory.lots.release")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockLotDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Release(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ReleaseStockLotCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(StockLotPayload.Release(body ?? default, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var lot = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.lots.released", "Lot released successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(lot, message));
    }

    /// <summary>
    /// Traces a lot: backward (the default) from a finished lot to the lots it was made from, or, with "direction=forward", from
    /// a raw lot to the lots made from it.
    /// </summary>
    /// <param name="id">The lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The traceability tree.</returns>
    [HttpGet("{id:guid}/traceability", Name = "inventory.lots.traceability")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LotTraceNodeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Traceability(Guid id, CancellationToken cancellationToken)
    {
        var forward = string.Equals(InventoryQuery.Text(Request.Query, "direction"), "forward", StringComparison.Ordinal);
        var tree = await mediator.Send(new GetLotTraceabilityQuery(id, forward), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.lots.traced", "Lot traceability retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(tree, message));
    }

    /// <summary>
    /// Reads the genealogy graph of a lot. "direction" is "backward", "forward" or "both" (the default).
    /// </summary>
    /// <param name="id">The lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The nodes, edges and summary of the graph.</returns>
    [HttpGet("{id:guid}/graph", Name = "inventory.lots.graph")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LotGraphDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Graph(Guid id, CancellationToken cancellationToken)
    {
        var graph = await mediator.Send(new GetLotGraphQuery(id, InventoryQuery.Text(Request.Query, "direction")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.lots.graph_retrieved", "Lot genealogy graph retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(graph, message));
    }

    /// <summary>
    /// Reads the recall dossier of a lot and of the lots made from it without changing anything. Needs the
    /// "inventory.lots.recall" permission.
    /// </summary>
    /// <param name="id">The lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dossier.</returns>
    [HttpGet("{id:guid}/recall", Name = "inventory.lots.recall-report")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LotRecallReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RecallReport(Guid id, CancellationToken cancellationToken)
    {
        var report = await mediator.Send(new GetLotRecallReportQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.lots.recall_report", "Lot recall dossier retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report, message));
    }

    /// <summary>
    /// Recalls a lot: the same dossier as the report and, with "quarantine" (true by default), the lot and every lot made from
    /// it are put in quarantine at once. Needs the "inventory.lots.recall" permission. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="id">The lot.</param>
    /// <param name="body">The optional quarantine flag, reason, status and cascade flag.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dossier.</returns>
    [HttpPost("{id:guid}/recall", Name = "inventory.lots.recall")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LotRecallReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Recall(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RecallLotCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(StockLotPayload.Recall(body ?? default, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var report = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.lots.recalled", "Lot recalled successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report, message));
    }

    /// <summary>
    /// Downloads the recall dossier of a lot as CSV ("format=csv", the default); "format=pdf" is not available yet. Needs the
    /// "inventory.lots.recall" permission.
    /// </summary>
    /// <param name="id">The lot.</param>
    /// <param name="format">The output format.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file.</returns>
    [HttpGet("{id:guid}/recall/export", Name = "inventory.lots.recall.export")]
    [Produces("text/csv", "application/json")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "text/csv")]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExportRecall(Guid id, [FromQuery] string? format, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportLotRecallQuery(id, format), cancellationToken).ConfigureAwait(false);
        Response.Headers.ContentDisposition = "attachment; filename=\"" + file.FileName + "\"";
        return File(file.Content.ToArray(), file.ContentType);
    }

    /// <summary>
    /// Uploads the certificate of analysis of a lot (multipart: "file" as a PDF, PNG or JPEG of at most 10 MB, and optionally
    /// "coa_reference", "certification_scheme" and "certification_date"); it replaces an earlier one. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The lot.</param>
    /// <param name="upload">The uploaded file.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lot with its certificate.</returns>
    [HttpPost("{id:guid}/coa", Name = "inventory.lots.coa.upload")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<StockLotDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> UploadCoa(Guid id, [FromForm(Name = "file")] IFormFile? upload, [FromServices] IValidator<UploadLotCoaCommand> validator, CancellationToken cancellationToken)
    {
        var file = await SafetySheetPayload.ReadFileAsync(upload, cancellationToken).ConfigureAwait(false);
        var form = SafetySheetPayload.ToJson(await Request.ReadFormAsync(cancellationToken).ConfigureAwait(false));
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(LotCoaPayload.Upload(form, reader, id, file), validator, cancellationToken).ConfigureAwait(false);
        var lot = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.lots.coa_uploaded", "Certificate of analysis uploaded successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(lot, message));
    }

    /// <summary>
    /// Downloads the certificate of analysis of a lot; a lot without one answers 404.
    /// </summary>
    /// <param name="id">The lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/coa", Name = "inventory.lots.coa.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadCoa(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadLotCoaQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
