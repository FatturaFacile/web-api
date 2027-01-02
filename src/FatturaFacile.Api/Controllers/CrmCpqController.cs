// <copyright file="CrmCpqController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Cpq;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Configure-price-quote: pricing rules, discount thresholds and quote configurations.</summary>
/// <param name="mediator">The request sender.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CrmCpqController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "crm";
    private const string Rule = "pricing_rule";
    private const string Threshold = "discount_threshold";
    private const string Quote = "quote_configuration";

    /// <summary>Lists the pricing rules.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("pricing-rules")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListPricingRules(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmPricingRulesQuery(), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "retrieved", Rule, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads a pricing rule.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("pricing-rules/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowPricingRule(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmPricingRulesQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result[0], "retrieved", Rule, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a pricing rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("pricing-rules")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StorePricingRule([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmPricingRuleCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Rule, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/pricing-rules/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Changes a pricing rule.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("pricing-rules/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdatePricingRule(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmPricingRuleCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Rule, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a pricing rule.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("pricing-rules/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyPricingRule(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmPricingRuleCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the discount thresholds.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("discount-thresholds")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListThresholds(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmDiscountThresholdsQuery(), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "retrieved", Threshold, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads a discount threshold.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("discount-thresholds/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowThreshold(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmDiscountThresholdsQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result[0], "retrieved", Threshold, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a discount threshold.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("discount-thresholds")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreThreshold([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmDiscountThresholdCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Threshold, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/discount-thresholds/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Changes a discount threshold.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("discount-thresholds/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateThreshold(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmDiscountThresholdCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Threshold, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a discount threshold.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("discount-thresholds/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyThreshold(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmDiscountThresholdCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the quote configurations.</summary>
    /// <param name="status">The status.</param>
    /// <param name="opportunityId">The opportunity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("quote-configurations")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListQuotes([FromQuery] string? status, [FromQuery(Name = "opportunity_id")] Guid? opportunityId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmQuoteConfigurationsQuery(Status: status, OpportunityId: opportunityId), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "retrieved", Quote, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads a quote configuration.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("quote-configurations/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowQuote(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmQuoteConfigurationsQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result[0], "retrieved", Quote, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a quote configuration.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("quote-configurations")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreQuote([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmQuoteConfigurationCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Quote, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/quote-configurations/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Changes a draft or rejected quote.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("quote-configurations/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateQuote(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmQuoteConfigurationCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Quote, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a draft or rejected quote.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("quote-configurations/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyQuote(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmQuoteConfigurationCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Computes the price of a quote without saving it.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("quote-configurations/preview")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> PreviewQuote([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var input = CrmBody.Read<SaveCrmQuoteConfigurationCommand>(body);
        var query = new PreviewCrmQuoteConfigurationQuery(new CrmQuoteInput(input.ProductConfigurationId, input.PartnerId, input.Quantity, input.UnitPrice, input.Currency, input.ExtraDiscountPercent));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "retrieved", Quote, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Submits a quote for approval.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("quote-configurations/{id:guid}/submit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SubmitQuote(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SubmitCrmQuoteConfigurationCommand(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Quote, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Approves a quote.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("quote-configurations/{id:guid}/approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ApproveQuote(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DecideCrmQuoteConfigurationCommand { Id = id, Decision = CrmQuoteStatuses.Approved }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Quote, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Rejects a quote with a reason.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("quote-configurations/{id:guid}/reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RejectQuote(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var command = CrmBody.Read<DecideCrmQuoteConfigurationCommand>(body) with { Id = id, Decision = CrmQuoteStatuses.Rejected };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Quote, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> AnswerAsync<T>(T result, string verb, string resource, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(result, await messages.ForResourceAsync(verb, resource, cancellationToken).ConfigureAwait(false)));
}
