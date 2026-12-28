// <copyright file="GovernanceObligationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Governance;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Governance;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The compliance obligations calendar with its seeded templates.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GovernanceRoutes.Root + "/obligations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GovernanceObligationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the obligations by due date.</summary>
    /// <param name="filter">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of obligations, or the values of a column.</returns>
    [HttpGet(Name = "governance.obligations.index")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GovObligationDto>>>(StatusCodes.Status200OK)]
    public Task<IActionResult> List([FromQuery] GovObligationListFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return ListCoreAsync(filter, cancellationToken);
    }

    /// <summary>Adds an obligation. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="input">The obligation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the obligation.</returns>
    [HttpPost(Name = "governance.obligations.store")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovObligationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Create([FromBody] GovObligationInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateGovObligationCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("governance.messages.obligation_created", "Obligation added.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Lists the templates, each flagged when the company already has it.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The templates.</returns>
    [HttpGet("templates", Name = "governance.obligations.templates")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GovObligationTemplateDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Templates(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListGovObligationTemplatesQuery(), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.templates_listed", "Templates loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates the obligations of the chosen templates that the company does not have yet.</summary>
    /// <param name="input">The choice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts.</returns>
    [HttpPost("seed-templates", Name = "governance.obligations.seed-templates")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovSeedObligationTemplatesResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> SeedTemplates([FromBody] GovSeedObligationTemplatesInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SeedGovObligationTemplatesCommand(input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.templates_seeded", "Obligations created from the templates.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows an obligation.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The obligation.</returns>
    [HttpGet("{id:guid}", Name = "governance.obligations.show")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<GovObligationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGovObligationQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.obligation_loaded", "Obligation loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes an open obligation.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The changes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The obligation.</returns>
    [HttpPut("{id:guid}", Name = "governance.obligations.update")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovObligationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] GovObligationInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateGovObligationCommand(id, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.obligation_updated", "Obligation updated.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records the fulfilment; a recurring obligation moves to its next due date. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The fulfilment, optional.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The obligation.</returns>
    [HttpPost("{id:guid}/complete", Name = "governance.obligations.complete")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovObligationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Complete(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] GovObligationCompleteInput? input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CompleteGovObligationCommand(id, input ?? new GovObligationCompleteInput()), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.obligation_completed", "Obligation completed.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Starts, suspends, cancels or reactivates an obligation.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The obligation.</returns>
    [HttpPost("{id:guid}/transition", Name = "governance.obligations.transition")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovObligationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Transition(Guid id, [FromBody] GovTransitionInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TransitionGovObligationCommand(id, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.obligation_status_changed", "Status changed.", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> ListCoreAsync(GovObligationListFilter filter, CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query);
        int? window = int.TryParse(filter.DueWithinDays, NumberStyles.Integer, CultureInfo.InvariantCulture, out var days) ? days : null;
        var query = new ListGovObligationsQuery(grid, filter.Framework, filter.Jurisdiction, filter.Status, filter.OwnerId, GovernanceRoutes.IsTrue(filter.Overdue), window, filter.Search);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("governance.messages.obligations_listed", "Obligations loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private async Task<IActionResult> AnswerAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
