// <copyright file="InventoryShelfLifeRulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.ShelfLife;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The customer and sales channel minimum residual shelf-life agreements of the active tenant (Laravel "CustomerShelfLifeRuleController",
/// route group "sales", module "inventory"). Precedence when several rules match: customer and item, customer and category, customer,
/// channel and item, channel and category, channel.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/shelf-life-rules")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryShelfLifeRulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the rules, the highest priority first, with the grid protocol. "customer_id", "sales_channel", "stock_item_id" and
    /// "is_active" keep the rules of a customer, channel or item, or the active (or inactive) ones.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of rules, or the bare values of a values request.</returns>
    [HttpGet("", Name = "sales.shelf-life-rules.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomerShelfLifeRuleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var (customer, customerRequested) = InventoryQuery.Uuid(Request.Query, "customer_id");
        var (item, itemRequested) = InventoryQuery.Uuid(Request.Query, "stock_item_id");
        var query = new ListShelfLifeRulesQuery(
            GridRequestReader.Read(Request.Query),
            customer,
            customerRequested,
            InventoryQuery.Text(Request.Query, "sales_channel"),
            item,
            itemRequested,
            InventoryQuery.Boolean(Request.Query, "is_active"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("sales.shelf_life_rules.listed", "Shelf-life rules retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a rule scoped to a customer or a sales channel (and optionally narrowed to an item or an item category) with the minimum
    /// residual days and / or percent, the enforcement mode and the reference date. Only an owner or admin may. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The fields of the rule.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule.</returns>
    [HttpPost("", Name = "sales.shelf-life-rules.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomerShelfLifeRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateShelfLifeRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(ShelfLifeRulePayload.Create(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.shelf_life_rules.created", "Shelf-life rule created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(rule, message));
    }

    /// <summary>
    /// Gets a rule with the names of its customer, item and item category and its specificity tier.
    /// </summary>
    /// <param name="id">The rule to show.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule.</returns>
    [HttpGet("{id:guid}", Name = "sales.shelf-life-rules.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomerShelfLifeRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var rule = await mediator.Send(new GetShelfLifeRuleQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.shelf_life_rules.retrieved", "Shelf-life rule retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rule, message));
    }

    /// <summary>
    /// Changes a rule (PUT or PATCH); a field that is not sent stays as it is and the rule must keep a customer or sales channel and
    /// residual days or a residual percent. Only an owner or admin may. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed rule.</returns>
    [HttpPut("{id:guid}", Name = "sales.shelf-life-rules.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomerShelfLifeRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateShelfLifeRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(ShelfLifeRulePayload.Update(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.shelf_life_rules.updated", "Shelf-life rule updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rule, message));
    }

    /// <summary>
    /// Deletes a rule. Only an owner or admin may.
    /// </summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "sales.shelf-life-rules.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteShelfLifeRuleCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.shelf_life_rules.deleted", "Shelf-life rule deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
