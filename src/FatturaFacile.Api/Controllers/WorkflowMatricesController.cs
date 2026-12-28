// <copyright file="WorkflowMatricesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Api.Workflows;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Workflows.Matrices;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The tiered approval matrices.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(WorkflowRoutes.Matrices)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WorkflowMatricesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The matrices by priority.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "workflows.matrices.index")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowMatrixDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListWorkflowMatricesQuery(GridRequestReader.Read(Request.Query), new QueryReader(Request.Query).ReadText("subject_type")), cancellationToken).ConfigureAwait(false);
        return result.IsValues
            ? Ok(ApiResponse.Values(result.Values!))
            : Ok(ApiResponse.Paged(result.Page!, await MessageAsync("matricesListed", "Approval matrices retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Creates a matrix.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "workflows.matrices.store")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowMatrixDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store(
        [FromBody] JsonElement body,
        [FromServices] IValidator<CreateWorkflowMatrixCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await WorkflowConfigurationPayload.ReadMatrixAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("matrixCreated", "Approval matrix created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>A dry run of the matrices.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("simulate", Name = "workflows.matrices.simulate")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<WorkflowSimulationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Simulate(
        [FromBody] JsonElement body,
        [FromServices] IValidator<SimulateWorkflowMatrixQuery> validator,
        CancellationToken cancellationToken)
    {
        var query = await WorkflowConfigurationPayload.ReadSimulationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("matrixSimulated", "Matrix evaluated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>One matrix.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "workflows.matrices.show")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<WorkflowMatrixDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWorkflowMatrixQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("matrixLoaded", "Approval matrix retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Replaces a matrix.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "workflows.matrices.update")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowMatrixDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<UpdateWorkflowMatrixCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await WorkflowConfigurationPayload.ReadMatrixAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("matrixUpdated", "Approval matrix updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a matrix.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "workflows.matrices.destroy")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteWorkflowMatrixCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(WorkflowRoutes.Messages + key, fallback, cancellationToken);
}
