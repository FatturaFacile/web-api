// <copyright file="CreditDisputesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CreditManagement;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.CreditManagement.Disputes;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The disputes raised by customers on invoices, module "credit-management".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/credit-management/disputes")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CreditDisputesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CreditScorecardController.Module;

    /// <summary>Lists the disputes, the latest first. Query filters: status, customer_id, case_id.</summary>
    /// <param name="status">Keeps one status: open, under_review, upheld or rejected.</param>
    /// <param name="customerId">Keeps one customer.</param>
    /// <param name="caseId">Keeps one case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of disputes, or the distinct values of a column.</returns>
    [HttpGet(Name = "credit-management.disputes.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DisputeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "customer_id")] string? customerId,
        [FromQuery(Name = "case_id")] string? caseId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDisputesQuery(GridRequestReader.Read(Request.Query), status, customerId, caseId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("credit_management.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Raises a dispute on an open invoice of a customer, for at most the amount still due. A dispute on an invoice under
    /// collection joins that case and makes it disputed. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dispute with the name of its customer.</returns>
    [HttpPost(Name = "credit-management.disputes.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DisputeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateDisputeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.DisputeAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.dispute_saved", "The dispute was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gets a dispute.</summary>
    /// <param name="id">The dispute.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dispute with the name of its customer.</returns>
    [HttpGet("{id:guid}", Name = "credit-management.disputes.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DisputeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDisputeQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Moves an open dispute to under review. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The dispute.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dispute with the name of its customer.</returns>
    [HttpPost("{id:guid}/review", Name = "credit-management.disputes.review")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DisputeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Review(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReviewDisputeCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.dispute_reviewed", "The dispute is under review.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Decides the dispute as upheld (credited_amount required, never above the disputed amount) or rejected. The case of the
    /// dispute re-reads its receivables and leaves the disputed status when no other dispute is open. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The dispute.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decided dispute.</returns>
    [HttpPost("{id:guid}/resolve", Name = "credit-management.disputes.resolve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DisputeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Resolve(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ResolveDisputeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.DisputeResolutionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.dispute_resolved", "The dispute was decided.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
