// <copyright file="QuoteApprovalTiersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sales;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The approval ladder of the quotes (Laravel "Cpq\QuoteApprovalTierController"), module "invoicing": per level the approver role
/// and the discount and margin limits above which a quote needs that level. Only the owners and the administrators change it.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/quote-approval-tiers")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QuoteApprovalTiersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the approval tiers of the active company, by level.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tiers.</returns>
    [HttpGet("", Name = "sales.quote-approval-tiers.index")]
    [ModuleAccess(QuotesController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<QuoteApprovalTierDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var tiers = await mediator.Send(new ListQuoteApprovalTiersQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_approval_tiers_list", "Quote approval tiers retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(tiers, message));
    }

    /// <summary>
    /// Creates an approval tier. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The "level", "name", "approver_role" and the optional limits and "is_active".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created tier.</returns>
    [HttpPost("", Name = "sales.quote-approval-tiers.store")]
    [ModuleAccess(QuotesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuoteApprovalTierDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveQuoteApprovalTierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QuoteApprovalTierPayload.ReadAsync(body, id: null, validator, cancellationToken).ConfigureAwait(false);
        var tier = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_approval_tier_saved", "Quote approval tier saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(tier, message));
    }

    /// <summary>
    /// Updates the supplied fields of an approval tier.
    /// </summary>
    /// <param name="id">The tier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated tier.</returns>
    [HttpPut("{id:guid}", Name = "sales.quote-approval-tiers.update")]
    [ModuleAccess(QuotesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuoteApprovalTierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveQuoteApprovalTierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QuoteApprovalTierPayload.ReadAsync(body, id, validator, cancellationToken).ConfigureAwait(false);
        var tier = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_approval_tier_saved", "Quote approval tier saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(tier, message));
    }

    /// <summary>
    /// Deletes an approval tier.
    /// </summary>
    /// <param name="id">The tier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "sales.quote-approval-tiers.destroy")]
    [ModuleAccess(QuotesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteQuoteApprovalTierCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
