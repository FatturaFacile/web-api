// <copyright file="GovernanceAuditsController.cs" company="Fattura Facile">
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

/// <summary>Internal audits.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The response messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GovernanceRoutes.Root + "/audits")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GovernanceAuditsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the audits.</summary>
    /// <param name="filter">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "governance.audits.index")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GovAuditDto>>>(StatusCodes.Status200OK)]
    public Task<IActionResult> List([FromQuery] GovAuditListFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return ListCoreAsync(filter, cancellationToken);
    }

    /// <summary>Plans an audit.</summary>
    /// <param name="input">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "governance.audits.store")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovAuditDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Create([FromBody] GovAuditInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateGovAuditCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("governance.messages.audit_created", "Audit planned.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows an audit.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "governance.audits.show")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<GovAuditDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGovAuditQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.audit_loaded", "Audit loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes an audit.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "governance.audits.update")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovAuditDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] GovAuditInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateGovAuditCommand(id, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.audit_updated", "Audit updated.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes the status of an audit.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/transition", Name = "governance.audits.transition")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovAuditDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Transition(Guid id, [FromBody] GovTransitionInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TransitionGovAuditCommand(id, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.audit_status_changed", "Status changed.", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> ListCoreAsync(GovAuditListFilter filter, CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query);
        var result = await mediator.Send(new ListGovAuditsQuery(grid, filter.Status, filter.AuditPlanId, filter.AuditType, GovernanceRoutes.IsTrue(filter.Late)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("governance.messages.audits_listed", "Audits loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private async Task<IActionResult> AnswerAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
