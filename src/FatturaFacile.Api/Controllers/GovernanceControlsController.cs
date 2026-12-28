// <copyright file="GovernanceControlsController.cs" company="Fattura Facile">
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

/// <summary>The controls library and the tests of the controls.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GovernanceRoutes.Root + "/controls")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GovernanceControlsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the controls by code.</summary>
    /// <param name="filter">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of controls, or the values of a column.</returns>
    [HttpGet(Name = "governance.controls.index")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GovControlDto>>>(StatusCodes.Status200OK)]
    public Task<IActionResult> List([FromQuery] GovControlListFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return ListCoreAsync(filter, cancellationToken);
    }

    /// <summary>Adds a control. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="input">The control.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the control.</returns>
    [HttpPost(Name = "governance.controls.store")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovControlDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Create([FromBody] GovControlInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateGovControlCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("governance.messages.control_created", "Control added.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a control with the risks it mitigates.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The control.</returns>
    [HttpGet("{id:guid}", Name = "governance.controls.show")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<GovControlDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGovControlQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.control_loaded", "Control loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes a control.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The changes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The control.</returns>
    [HttpPut("{id:guid}", Name = "governance.controls.update")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovControlDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] GovControlInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateGovControlCommand(id, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.control_updated", "Control updated.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the tests of a control, most recent first.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tests.</returns>
    [HttpGet("{id:guid}/tests", Name = "governance.controls.tests.index")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GovControlTestDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Tests(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListGovControlTestsQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.tests_listed", "Tests loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records the test of an active control. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The result.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the test.</returns>
    [HttpPost("{id:guid}/tests", Name = "governance.controls.tests.store")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovControlTestDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> RecordTest(Guid id, [FromBody] GovControlTestInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecordGovControlTestCommand(id, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("governance.messages.test_recorded", "Test recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    private async Task<IActionResult> ListCoreAsync(GovControlListFilter filter, CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query);
        var result = await mediator.Send(new ListGovControlsQuery(grid, filter.Status, filter.ControlType, filter.Frequency, filter.OwnerId, filter.RiskId, GovernanceRoutes.IsTrue(filter.TestOverdue), filter.Search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("governance.messages.controls_listed", "Controls loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private async Task<IActionResult> AnswerAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
