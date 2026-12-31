// <copyright file="BusinessIntelligenceCalculatedMeasuresController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BusinessIntelligence;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.BusinessIntelligence;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The calculated measures of the company.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(BusinessIntelligenceRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BusinessIntelligenceCalculatedMeasuresController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the calculated measures.</summary>
    /// <param name="dataset">An optional dataset.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The answer.</returns>
    [HttpGet("calculated-measures", Name = "business-intelligence.calculated-measures.index")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CalculatedMeasureDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery] string? dataset, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCalculatedMeasuresQuery(GridRequestReader.Read(Request.Query), dataset), cancellationToken).ConfigureAwait(false);
        return result.IsValues
            ? Ok(ApiResponse.Values(result.Values!))
            : Ok(ApiResponse.Paged(result.Page!, await MessageAsync("measuresListed", "Calculated measures retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Creates a calculated measure.</summary>
    /// <param name="body">The measure.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The answer.</returns>
    [HttpPost("calculated-measures", Name = "business-intelligence.calculated-measures.store")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CalculatedMeasureDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCalculatedMeasureCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CalculatedMeasurePayload.ReadCreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("measureCreated", "Calculated measure created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads a calculated measure.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The answer.</returns>
    [HttpGet("calculated-measures/{id:guid}", Name = "business-intelligence.calculated-measures.show")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module)]
    [ProducesResponseType<ApiResponse<CalculatedMeasureDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCalculatedMeasureQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("measureLoaded", "Calculated measure retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes a calculated measure.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The changes.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The answer.</returns>
    [HttpPut("calculated-measures/{id:guid}", Name = "business-intelligence.calculated-measures.update")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CalculatedMeasureDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCalculatedMeasureCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CalculatedMeasurePayload.ReadUpdateAsync(body, id, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("measureUpdated", "Calculated measure updated", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Deletes a calculated measure.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("calculated-measures/{id:guid}", Name = "business-intelligence.calculated-measures.destroy")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCalculatedMeasureCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(BusinessIntelligenceRoutes.Messages + key, fallback, cancellationToken);
}
