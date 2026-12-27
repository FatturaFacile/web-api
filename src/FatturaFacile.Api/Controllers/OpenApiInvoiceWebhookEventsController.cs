// <copyright file="OpenApiInvoiceWebhookEventsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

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

/// <summary>The callbacks received from OpenAPI.com.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(OaiRoutes.Root + "/webhook-events")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class OpenApiInvoiceWebhookEventsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the callbacks, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet(Name = "openapi-invoice.webhook-events.index")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OaiWebhookEventDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListOaiWebhookEventsQuery(GridRequestReader.Read(Request.Query), query.ReadText("status"), query.ReadText("event"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("openapi_invoice.messages.listed", "Loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Shows one callback.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The callback.</returns>
    [HttpGet("{id:guid}", Name = "openapi-invoice.webhook-events.show")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<OaiWebhookEventDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var callback = await mediator.Send(new GetOaiWebhookEventQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.loaded", "Loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(callback, message));
    }

    /// <summary>Applies a failed or stuck callback again.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The callback.</returns>
    [HttpPost("{id:guid}/reprocess", Name = "openapi-invoice.webhook-events.reprocess")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiWebhookEventDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reprocess(Guid id, CancellationToken cancellationToken)
    {
        var callback = await mediator.Send(new ReprocessOaiWebhookEventCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.webhook_reprocessed", "Callback processed again.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(callback, message));
    }
}
