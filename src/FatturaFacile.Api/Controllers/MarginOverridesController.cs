// <copyright file="MarginOverridesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Pricing;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Pricing.MarginOverrides;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The margin override approvals: a supervisor authorizes a document whose margin is below the policy minimum, module "pricing"
/// (Laravel "MarginApprovalController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/pricing/margin-overrides")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MarginOverridesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Resource = "margin_override";

    /// <summary>Lists the approvals as a grid page, latest first; the document narrows the list.</summary>
    /// <param name="documentId">The document to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of approvals, or the distinct values of a column.</returns>
    [HttpGet("", Name = "pricing.margin-overrides.index")]
    [ModuleAccess(PricingItemsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MarginOverrideApprovalDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery(Name = "document_id")] Guid? documentId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListMarginOverridesQuery(GridRequestReader.Read(Request.Query), documentId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Gets the margin of a stored quote or order, for the guardrail badge before confirming it.</summary>
    /// <param name="documentType">The document type: sales_quote or sales_order.</param>
    /// <param name="documentId">The document identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verdict of the guardrail.</returns>
    [HttpGet("check/{documentType}/{documentId:guid}", Name = "pricing.margin-overrides.check")]
    [ModuleAccess(PricingItemsController.Module)]
    [ProducesResponseType<ApiResponse<MarginCheckDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Check(string documentType, Guid documentId, CancellationToken cancellationToken)
    {
        var check = await mediator.Send(new CheckMarginOverrideQuery(documentType, documentId), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(check, message));
    }

    /// <summary>
    /// Authorizes a document whose margin is below the minimum: the caller must be an owner, an administrator, hold the role
    /// the policy asks for or the "pricing.approve" permission. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The approval.</returns>
    [HttpPost("approve", Name = "pricing.margin-overrides.approve")]
    [ModuleAccess(PricingItemsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MarginOverrideApprovalDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve([FromBody] JsonElement body, [FromServices] IValidator<ApproveMarginOverrideCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PricingPayload.MarginOverrideAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var approval = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(approval, message));
    }
}
