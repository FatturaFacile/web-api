// <copyright file="TravelTripWorkflowController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Travel;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Travel;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The approval and settlement steps of a business trip.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/travel/trips/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TravelTripWorkflowController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "travel";

    /// <summary>Records the day the advance of an approved or completed trip was paid (owners, administrators, accountants or travel.reconcile).</summary>
    /// <param name="id">The trip.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("advance-paid", Name = "travel.trips.advance-paid")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelTripDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AdvancePaid(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<MarkAdvancePaidCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TravelPayload.AdvancePaidAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.advance_paid", "Advance recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Approves a submitted trip, optionally changing the advance; never the own trip, except for the owner of the company.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="body">The optional request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("approve", Name = "travel.trips.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelTripDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<ApproveTripCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await TravelPayload.ApproveAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.trip_approved", "Trip approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Sends a draft trip to approval.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("submit", Name = "travel.trips.submit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelTripDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SubmitTripCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.trip_submitted", "Trip submitted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Takes a submitted trip back to draft, before it is decided.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("withdraw", Name = "travel.trips.withdraw")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelTripDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Withdraw(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new WithdrawTripCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.trip_withdrawn", "Trip withdrawn", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Rejects a submitted trip with the reason the employee reads; same approvers as approve.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("reject", Name = "travel.trips.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelTripDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RejectTripCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TravelPayload.RejectAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.trip_rejected", "Trip rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Takes a rejected trip back to draft so that it can be corrected and submitted again.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("reopen", Name = "travel.trips.reopen")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelTripDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reopen(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReopenTripCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.trip_reopened", "Trip reopened", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Settles a completed trip against the advance and freezes the figures (owners, administrators, accountants or travel.reconcile).</summary>
    /// <param name="id">The trip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("reconcile", Name = "travel.trips.reconcile")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelTripDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reconcile(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReconcileTripCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.trip_reconciled", "Trip reconciled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows the live reconciliation of the trip.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("reconciliation", Name = "travel.trips.reconciliation")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TravelReconciliationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reconciliation(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetReconciliationQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.trip_reconciliation", "Trip reconciliation", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows the report of the trip: plan against actual, with the reconciliation.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("report", Name = "travel.trips.report")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TravelReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Report(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTripReportQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.trip_report", "Trip report", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Completes an approved trip that has started.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("complete", Name = "travel.trips.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelTripDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Complete(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CompleteTripCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.trip_completed", "Trip completed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
