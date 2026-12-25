// <copyright file="CustomsForwardingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Customs;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Customs.Consolidations;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Customs.Quotes;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The forwarding quotes and consolidations (Laravel "QuoteController" and "ConsolidationController", module "customs").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/customs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomsForwardingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CustomsSettingsController.Module;

    private const string CsrfRule = "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)";

    private const string CsrfReason = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.";

    /// <summary>Lists the quotes of a dossier, newest first.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dossiers/{id:guid}/quotes", Name = "customs.dossiers.quotes.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomsQuoteDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Quotes(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCustomsDossierQuotesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.quotes_listed", "Quotes retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Quotes a dossier from the tariff grid. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body, optional.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dossiers/{id:guid}/quotes/from-grid", Name = "customs.dossiers.quotes.from-grid")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsQuoteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> QuoteFromGrid(Guid id, [FromBody] JsonElement? body, CancellationToken cancellationToken)
    {
        var command = await CustomsForwardingPayload.GridQuoteAsync(id, body ?? default, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "customs.message.quote_created", "Quote created.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Quotes a dossier with free lines. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dossiers/{id:guid}/quotes/spot", Name = "customs.dossiers.quotes.spot")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsQuoteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SpotQuote(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateCustomsSpotQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsForwardingPayload.SpotQuoteAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "customs.message.quote_created", "Quote created.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Marks a quote as sent, accepted or rejected.</summary>
    /// <param name="id">The quote.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("quotes/{id:guid}/status", Name = "customs.quotes.status")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsQuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> QuoteStatus(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SetCustomsQuoteStatusCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsForwardingPayload.QuoteStatusAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.quote_status_changed", "Quote updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the consolidations with their dossiers, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("consolidations", Name = "customs.consolidations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomsConsolidationDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Consolidations(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCustomsConsolidationsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "customs.message.consolidations_listed", "Consolidations retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a consolidation. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("consolidations", Name = "customs.consolidations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsConsolidationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreConsolidation([FromBody] JsonElement body, [FromServices] IValidator<CreateCustomsConsolidationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsForwardingPayload.ConsolidationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "customs.message.consolidation_created", "Consolidation created.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Puts a dossier on a consolidation.</summary>
    /// <param name="id">The consolidation.</param>
    /// <param name="dossierId">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("consolidations/{id:guid}/dossiers/{dossierId:guid}", Name = "customs.consolidations.dossiers.attach")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsDossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> Attach(Guid id, Guid dossierId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AttachCustomsConsolidationDossierCommand(id, dossierId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.consolidation_dossier_added", "Dossier added to the consolidation.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shares the freight of a consolidation among its dossiers by weight.</summary>
    /// <param name="id">The consolidation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("consolidations/{id:guid}/allocate", Name = "customs.consolidations.allocate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomsConsolidationShareDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> Allocate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AllocateCustomsConsolidationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.consolidation_allocated", "Freight shared out.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> CreatedAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
