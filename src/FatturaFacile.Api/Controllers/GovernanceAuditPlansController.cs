// <copyright file="GovernanceAuditPlansController.cs" company="Fattura Facile">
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

/// <summary>The annual internal audit plans.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GovernanceRoutes.Root + "/audit-plans")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GovernanceAuditPlansController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the plans, latest year first.</summary>
    /// <param name="status">Only in this state.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of plans, or the values of a column.</returns>
    [HttpGet(Name = "governance.audit-plans.index")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GovAuditPlanDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query);
        var result = await mediator.Send(new ListGovAuditPlansQuery(grid, status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("governance.messages.audit_plans_listed", "Audit plans loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates the draft plan of a year. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="input">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the plan.</returns>
    [HttpPost(Name = "governance.audit-plans.store")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovAuditPlanDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Create([FromBody] GovAuditPlanInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateGovAuditPlanCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("governance.messages.audit_plan_created", "Audit plan created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a plan with its audits.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    [HttpGet("{id:guid}", Name = "governance.audit-plans.show")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<GovAuditPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGovAuditPlanQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.audit_plan_loaded", "Audit plan loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes a plan that is not closed.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The changes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    [HttpPut("{id:guid}", Name = "governance.audit-plans.update")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovAuditPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] GovAuditPlanInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateGovAuditPlanCommand(id, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.audit_plan_updated", "Audit plan updated.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Approves a draft plan or closes an approved one.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    [HttpPost("{id:guid}/transition", Name = "governance.audit-plans.transition")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovAuditPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Transition(Guid id, [FromBody] GovTransitionInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TransitionGovAuditPlanCommand(id, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.audit_plan_status_changed", "Status changed.", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> AnswerAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
