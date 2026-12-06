// <copyright file="ProcurementApprovalMatricesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The approval matrices of purchase orders and requisitions (Laravel "ProcurementConfigurationController", module
/// "procurement"): the levels of approval by amount and, optionally, cost center.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/approval-matrices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementApprovalMatricesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the active approval matrices of purchase orders and requisitions with their levels (not paged).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matrices.</returns>
    [HttpGet("", Name = "procurement.approval-matrices.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ApprovalMatrixDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var matrices = await mediator.Send(new ListProcurementApprovalMatricesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.approval_matrices_retrieved", "Approval matrices retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(matrices, message));
    }

    /// <summary>
    /// Creates an approval matrix: levels by amount, optionally restricted to a cost center. Send an "Idempotency-Key" header
    /// to make retries safe.
    /// </summary>
    /// <param name="body">The matrix fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created matrix.</returns>
    [HttpPost("", Name = "procurement.approval-matrices.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ApprovalMatrixDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateProcurementApprovalMatrixCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ApprovalMatrixPayload.Parse(body, procurement: true).EnsureProcurementAsync(validator, cancellationToken).ConfigureAwait(false);
        var matrix = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.approval_matrix_created", "Approval matrix created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(matrix, message));
    }

    /// <summary>
    /// Removes an approval matrix; workflows already running keep their levels.
    /// </summary>
    /// <param name="id">The matrix.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("{id:guid}", Name = "procurement.approval-matrices.destroy")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteProcurementApprovalMatrixCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
