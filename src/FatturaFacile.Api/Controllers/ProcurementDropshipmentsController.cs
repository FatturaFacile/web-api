// <copyright file="ProcurementDropshipmentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The dropshipments of the procurement module (Laravel "PurchaseOrderFulfilmentController" dropship routes, module
/// "procurement"): the supplier ships straight to the customer of a dropship sales order.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/dropshipments")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementDropshipmentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the dropshipments, newest first, optionally by "status" and "sales_order_id".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "procurement.dropshipments.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(DropshipmentHttp.ReadList(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.dropshipments_retrieved", "Dropshipments retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ProcurementHttp.Envelope(result, message));
    }

    /// <summary>
    /// Places the supplier order of a dropship sales order and creates the dropshipment. A second request for the same sales
    /// order and supplier returns the existing dropshipment. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The sales order, the supplier, the delivery address and the lines.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dropshipment.</returns>
    [HttpPost("", Name = "procurement.dropshipments.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DropshipmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateDropshipmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DropshipmentPayload.Parse(body).EnsureAsync(validator, cancellationToken).ConfigureAwait(false);
        var dropship = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.dropshipment_created", "Dropshipment created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(dropship, message));
    }

    /// <summary>
    /// Shows a dropshipment with its virtual stock movements.
    /// </summary>
    /// <param name="id">The dropshipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dropshipment with its virtual stock movements.</returns>
    [HttpGet("{id:guid}", Name = "procurement.dropshipments.show")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<DropshipmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var dropship = await mediator.Send(new GetDropshipmentQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.dropshipment_retrieved", "Dropshipment retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dropship, message));
    }

    /// <summary>
    /// Issues the custom transport document of a dropshipment (once; a second call returns the same document). Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The dropshipment.</param>
    /// <param name="body">The transport details.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dropshipment with the document.</returns>
    [HttpPost("{id:guid}/ddt", Name = "procurement.dropshipments.ddt")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DropshipmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ddt(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<IssueDropshipmentDdtCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DropshipTransportPayload.Parse(body).EnsureAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var dropship = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.dropshipment_ddt_issued", "Transport document issued successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dropship, message));
    }

    /// <summary>
    /// Records the delivery notice of the supplier: virtual stock movements, received quantities and the authorization to
    /// invoice the customer. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The dropshipment.</param>
    /// <param name="body">The delivery notice.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dropshipment with its virtual stock movements.</returns>
    [HttpPost("{id:guid}/deliveries", Name = "procurement.dropshipments.deliveries")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DropshipmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Deliveries(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordDropshipmentDeliveryCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DropshipDeliveryPayload.Parse(body).EnsureAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var dropship = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.dropshipment_delivery_recorded", "Delivery recorded successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dropship, message));
    }

    /// <summary>
    /// Forces the VAT scheme of a dropshipment (owners, administrators, accountants, CFOs and procurement managers only; not
    /// possible once the invoicing is authorized). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The dropshipment.</param>
    /// <param name="body">The scheme and the reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dropshipment with the forced scheme.</returns>
    [HttpPut("{id:guid}/vat-scheme", Name = "procurement.dropshipments.vat-scheme.override")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DropshipmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> OverrideVatScheme(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<OverrideDropshipmentVatSchemeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DropshipVatSchemePayload.Parse(body).EnsureAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var dropship = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.dropshipment_vat_scheme_overridden", "VAT scheme overridden successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dropship, message));
    }

    /// <summary>
    /// Determines the VAT scheme again from the countries of buyer, supplier, customer and delivery, discarding a manual
    /// override. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The dropshipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dropshipment with the resolved scheme.</returns>
    [HttpPost("{id:guid}/vat-scheme/recompute", Name = "procurement.dropshipments.vat-scheme.recompute")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DropshipmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RecomputeVatScheme(Guid id, CancellationToken cancellationToken)
    {
        var dropship = await mediator.Send(new RecomputeDropshipmentVatSchemeCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.dropshipment_vat_scheme_recomputed", "VAT scheme recomputed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dropship, message));
    }
}
