// <copyright file="TravelTripItemsController.cs" company="Fattura Facile">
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

/// <summary>The itinerary legs, mileage claims and linked expenses of a business trip.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/travel/trips/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TravelTripItemsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "travel";

    /// <summary>Lists the expenses linked to the trip with their status and whether they count in the reconciliation.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("expenses", Name = "travel.expenses.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TravelLinkedExpenseDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExpensesIndex(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTripExpensesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.trip_expenses", "Trip expenses", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Links an expense of the company to the trip.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("expenses", Name = "travel.expenses.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelExpenseLinkDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExpensesStore(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<LinkTripExpenseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TravelPayload.LinkExpenseAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.expense_linked", "Expense linked", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Detaches an expense from the trip; the expense itself is untouched.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="itemId">The expense.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("expenses/{itemId:guid}", Name = "travel.expenses.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExpensesDestroy(Guid id, Guid itemId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new UnlinkTripExpenseCommand(id, itemId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Adds a leg to the itinerary.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("legs", Name = "travel.legs.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelLegDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> LegsStore(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveLegCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TravelPayload.LegAsync(id, legId: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.leg_added", "Leg added", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Replaces a leg of the itinerary.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="itemId">The leg.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("legs/{itemId:guid}", Name = "travel.legs.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelLegDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> LegsUpdate(Guid id, Guid itemId, [FromBody] JsonElement body, [FromServices] IValidator<SaveLegCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TravelPayload.LegAsync(id, itemId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.leg_updated", "Leg updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes a leg from the itinerary.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="itemId">The leg.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("legs/{itemId:guid}", Name = "travel.legs.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> LegsDestroy(Guid id, Guid itemId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteLegCommand(id, itemId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Claims the mileage reimbursement of a journey with the own vehicle.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("mileage-claims", Name = "travel.mileage-claims.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelMileageClaimDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MileageClaimsStore(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateMileageClaimCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TravelPayload.MileageClaimAsync(id, claimId: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.mileage_claimed", "Mileage claimed", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Replaces a mileage claim; the amount is calculated again with the rate in force.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="itemId">The claim.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("mileage-claims/{itemId:guid}", Name = "travel.mileage-claims.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelMileageClaimDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MileageClaimsUpdate(Guid id, Guid itemId, [FromBody] JsonElement body, [FromServices] IValidator<CreateMileageClaimCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TravelPayload.MileageClaimAsync(id, itemId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.mileage_updated", "Mileage claim updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes a mileage claim.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="itemId">The claim.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("mileage-claims/{itemId:guid}", Name = "travel.mileage-claims.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MileageClaimsDestroy(Guid id, Guid itemId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteMileageClaimCommand(id, itemId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the calculated per-diem days of the trip; the totals are in the meta.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("per-diem", Name = "travel.per-diem.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TravelPerDiemDayDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PerDiemIndex(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPerDiemQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.per_diem_days", "Per-diem days", cancellationToken).ConfigureAwait(false);
        return Ok(PerDiemEnvelope(result, message));
    }

    /// <summary>Calculates the per-diem days of the trip from the rate table, replacing the days already calculated.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="body">The optional request body with the meals and lodging provided by day.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("per-diem", Name = "travel.per-diem.calculate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TravelPerDiemDayDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PerDiemCalculate(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<CalculatePerDiemCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await TravelPayload.PerDiemAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.per_diem_calculated", "Per-diem days calculated", cancellationToken).ConfigureAwait(false);
        return Ok(PerDiemEnvelope(result, message));
    }

    private static ApiResponse<IReadOnlyList<TravelPerDiemDayDto>> PerDiemEnvelope(TravelPerDiemResultDto result, string message) =>
        ApiResponse.Success(
            result.Days,
            message,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["totals"] = result.Totals });
}
