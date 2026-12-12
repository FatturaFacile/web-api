// <copyright file="InventoryLandedCostsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.LandedCosts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Landed costs of the inventory (Laravel "LandedCostDocumentController", module "inventory"): freight, duty, insurance and brokerage
/// spread over the cost layers of goods receipts, applied with an entry and reversed with a mirror document.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/landed-costs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryLandedCostsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>Lists the landed cost documents, newest first.</summary>
    /// <param name="status">The status to keep.</param>
    /// <param name="receiptId">The receipt the documents are spread over.</param>
    /// <param name="from">The first document date (yyyy-MM-dd).</param>
    /// <param name="to">The last document date (yyyy-MM-dd).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of documents, or the distinct values of a column.</returns>
    [HttpGet("", Name = "inventory.landed-costs.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InventoryLandedCostDocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "receipt_id")] string? receiptId,
        [FromQuery(Name = "from")] string? from,
        [FromQuery(Name = "to")] string? to,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListInventoryLandedCostsQuery(GridRequestReader.Read(Request.Query), status, receiptId, from, to), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.landed_costs.listed", "Landed cost documents retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a draft landed cost document; the response includes the allocation preview.</summary>
    /// <param name="body">The document.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft.</returns>
    [HttpPost("", Name = "inventory.landed-costs.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryLandedCostDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateInventoryLandedCostCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LandedCostPayloads.CreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var document = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.landed_costs.created", "Landed cost document created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("inventory.landed-costs.show", new { id = document.Id, version = "1" }, ApiResponse.Created(document, message));
    }

    /// <summary>Computes the allocation of a landed cost without storing anything.</summary>
    /// <param name="body">The document.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The shares and their totals.</returns>
    [HttpPost("preview", Name = "inventory.landed-costs.preview")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LandedCostPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview([FromBody] JsonElement body, [FromServices] IValidator<PreviewInventoryLandedCostQuery> validator, CancellationToken cancellationToken)
    {
        var query = await LandedCostPayloads.PreviewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var preview = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.landed_costs.previewed", "Landed cost allocation computed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>Gets a landed cost document; a draft shows its live allocation preview.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The landed cost document.</returns>
    [HttpGet("{id:guid}", Name = "inventory.landed-costs.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<InventoryLandedCostDocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var document = await mediator.Send(new GetInventoryLandedCostQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.landed_costs.retrieved", "Landed cost document retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(document, message));
    }

    /// <summary>Applies a draft: stores the shares, raises the layers and the average cost and books the entry.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The applied document.</returns>
    [HttpPost("{id:guid}/apply", Name = "inventory.landed-costs.apply")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryLandedCostDocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Apply(Guid id, CancellationToken cancellationToken)
    {
        var document = await mediator.Send(new ApplyInventoryLandedCostCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.landed_costs.applied", "Landed cost document applied successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(document, message));
    }

    /// <summary>Reverses an applied document with a reversal document of negative amounts and the mirror entry.</summary>
    /// <param name="id">The document.</param>
    /// <param name="body">The reason.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reversal document.</returns>
    [HttpPost("{id:guid}/reverse", Name = "inventory.landed-costs.reverse")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryLandedCostDocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reverse(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ReverseInventoryLandedCostCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LandedCostPayloads.ReverseAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var reversal = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.landed_costs.reversed", "Landed cost document reversed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(reversal, message));
    }
}
