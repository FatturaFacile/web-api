// <copyright file="FiscalPromotionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Controllers;

/// <summary>POS promotions and the preview of what a ticket would get.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
/// <param name="json">The JSON settings of the API.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal-retail/pos/promotions")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(FiscalRetailModule.Name)]
public sealed class FiscalPromotionsController(ISender mediator, ResourceMessages messages, IOptions<JsonOptions> json) : ControllerBase
{
    /// <summary>Lists the promotions, by priority.</summary>
    /// <param name="type">The kind filter.</param>
    /// <param name="isActive">The in-use filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet(Name = "api.v1.fiscal-retail.pos.promotions.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RetailPromotionDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery] string? type, [FromQuery(Name = "is_active")] string? isActive, CancellationToken cancellationToken)
    {
        bool? active = isActive switch
        {
            "1" or "true" => true,
            "0" or "false" => false,
            _ => null,
        };
        var result = await mediator.Send(new ListRetailPromotionsQuery(GridRequestReader.Read(Request.Query), type, active), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("fiscal_retail.promotions_retrieved", "Promotions retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a promotion.</summary>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost(Name = "api.v1.fiscal-retail.pos.promotions.store")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RetailPromotionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] RetailPromotionInput body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateRetailPromotionCommand(body), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.promotion_created", "Promotion created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Gets what a ticket would cost with the promotions running now, registering nothing.</summary>
    /// <param name="body">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("preview", Name = "api.v1.fiscal-retail.pos.promotions.preview")]
    [ProducesResponseType<ApiResponse<RetailTicketPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview([FromBody] PreviewRetailPromotionsQuery body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.promotions_previewed", "Ticket preview computed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets a promotion.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}", Name = "api.v1.fiscal-retail.pos.promotions.show")]
    [ProducesResponseType<ApiResponse<RetailPromotionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRetailPromotionQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.promotion_retrieved", "Promotion retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a promotion: only the fields sent change.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The fields sent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("{id:guid}", Name = "api.v1.fiscal-retail.pos.promotions.update")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RetailPromotionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var (input, sent) = Read(body);
        var result = await mediator.Send(new UpdateRetailPromotionCommand(id, input, sent), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.promotion_updated", "Promotion updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes a promotion.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "api.v1.fiscal-retail.pos.promotions.destroy")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteRetailPromotionCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private (RetailPromotionInput Input, IReadOnlySet<string> Sent) Read(JsonElement body)
    {
        if (body.ValueKind == JsonValueKind.Object)
        {
            try
            {
                var input = body.Deserialize<RetailPromotionInput>(json.Value.JsonSerializerOptions)!;
                var sent = new HashSet<string>(StringComparer.Ordinal);
                using var properties = body.EnumerateObject();
                foreach (var property in properties)
                {
                    _ = sent.Add(property.Name);
                }

                return (input, sent);
            }
            catch (JsonException)
            {
                throw new FieldRuleViolationException("validation_failed", nameof(body), "A field has the wrong type.");
            }
        }

        throw new FieldRuleViolationException("validation_failed", nameof(body), "The body must be an object.");
    }
}
