// <copyright file="GovernanceRisksController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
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

namespace FatturaFacile.Api.Controllers;

/// <summary>The risk register: scoring, treatment, links to controls and the status flow.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GovernanceRoutes.Root + "/risks")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GovernanceRisksController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the risks, highest inherent score first.</summary>
    /// <param name="status">Only in this state.</param>
    /// <param name="category">Only of this category.</param>
    /// <param name="rating">Only with this inherent rating.</param>
    /// <param name="ownerId">Only of this owner.</param>
    /// <param name="reviewOverdue">Only with a late review when true.</param>
    /// <param name="search">Part of the code or title.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of risks, or the values of a column.</returns>
    [HttpGet(Name = "governance.risks.index")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GovRiskDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "category")] string? category,
        [FromQuery(Name = "rating")] string? rating,
        [FromQuery(Name = "owner_id")] string? ownerId,
        [FromQuery(Name = "review_overdue")] string? reviewOverdue,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query);
        var result = await mediator.Send(new ListGovRisksQuery(grid, status, category, rating, ownerId, GovernanceRoutes.IsTrue(reviewOverdue), search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("governance.messages.risks_listed", "Risks loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Registers a risk. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="input">The risk.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the risk.</returns>
    [HttpPost(Name = "governance.risks.store")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovRiskDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Create([FromBody] GovRiskInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateGovRiskCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("governance.messages.risk_created", "Risk registered.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a risk with its controls.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The risk.</returns>
    [HttpGet("{id:guid}", Name = "governance.risks.show")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<GovRiskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGovRiskQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.risk_loaded", "Risk loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes a risk that is not closed.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The changes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The risk.</returns>
    [HttpPut("{id:guid}", Name = "governance.risks.update")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovRiskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] GovRiskInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateGovRiskCommand(id, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.risk_updated", "Risk updated.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a risk that no open finding refers to.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("{id:guid}", Name = "governance.risks.destroy")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteGovRiskCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Replaces the controls that mitigate a risk.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The controls.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The risk with its controls.</returns>
    [HttpPut("{id:guid}/controls", Name = "governance.risks.controls")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovRiskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> SyncControls(Guid id, [FromBody] GovRiskControlsInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SyncGovRiskControlsCommand(id, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.risk_controls_saved", "Controls linked.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Moves a risk to assessed, treating, accepted or closed.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The risk.</returns>
    [HttpPost("{id:guid}/transition", Name = "governance.risks.transition")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovRiskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Transition(Guid id, [FromBody] GovTransitionInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TransitionGovRiskCommand(id, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.risk_status_changed", "Status changed.", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> AnswerAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
