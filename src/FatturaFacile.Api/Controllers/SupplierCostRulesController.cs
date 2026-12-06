// <copyright file="SupplierCostRulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Purchases;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Purchases.CostRules;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Cost account rules of the suppliers (Laravel "SupplierCostRuleController", modules "procurement" and "ledger"): a rule
/// assigns the cost account of the received lines whose description holds a keyword, for one supplier or for all of them.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/purchases/cost-rules")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierCostRulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module of the general ledger, whose cost accounts the rules assign.
    /// </summary>
    public const string LedgerModule = "ledger";

    /// <summary>
    /// Lists the cost rules, the keyword rules first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    [HttpGet("", Name = "purchases.cost-rules.index")]
    [ModuleAccess(PurchaseOrdersController.Module)]
    [ModuleAccess(LedgerModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SupplierCostRuleDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var rules = await mediator.Send(new ListSupplierCostRulesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.cost_rules_list", "Cost rules retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rules, message));
    }

    /// <summary>
    /// Creates a cost rule. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The rule fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created rule.</returns>
    [HttpPost("", Name = "purchases.cost-rules.store")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ModuleAccess(LedgerModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierCostRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSupplierCostRuleCommand> validator, CancellationToken cancellationToken)
    {
        var payload = SupplierCostRulePayload.Parse(body);
        var rule = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.cost_rule_created", "Cost rule created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(rule, message));
    }

    /// <summary>
    /// Deletes a cost rule.
    /// </summary>
    /// <param name="id">The rule identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "purchases.cost-rules.destroy")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ModuleAccess(LedgerModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSupplierCostRuleCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.cost_rule_deleted", "Cost rule deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
