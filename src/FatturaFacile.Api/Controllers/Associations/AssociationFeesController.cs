// <copyright file="AssociationFeesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.FeeAssignments;
using FatturaFacile.Application.Associations.Payments;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>What participants owe and what they paid.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationFeesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Lists the fees assigned (grid protocol).</summary>
    /// <param name="memberId">The member filter.</param>
    /// <param name="courseId">The course filter.</param>
    /// <param name="status">The status filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("fee-assignments", Name = "associations.fee-assignments.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FeeAssignmentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery(Name = "member_id")] Guid? memberId, [FromQuery(Name = "course_id")] Guid? courseId, [FromQuery] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListFeeAssignmentsQuery(GridRequestReader.Read(Request.Query), memberId, courseId, status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.fee_assignments_loaded", "Fees retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Assigns a fee plan to a person.</summary>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("fee-assignments", Name = "associations.fee-assignments.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FeeAssignmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store([FromBody] AssignFeePayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return StoreCoreAsync(payload, cancellationToken);
    }

    /// <summary>Cancels a fee and its open instalments.</summary>
    /// <param name="id">The assignment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("fee-assignments/{id:guid}/cancel", Name = "associations.fee-assignments.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FeeAssignmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelFeeAssignmentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.fee_cancelled", "Fee cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reverses a recorded payment.</summary>
    /// <param name="id">The payment.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("fee-payments/{id:guid}/reverse", Name = "associations.fee-payments.reverse")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FeePaymentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Reverse(Guid id, [FromBody] ReverseFeePaymentPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return ReverseCoreAsync(id, payload, cancellationToken);
    }

    private async Task<IActionResult> StoreCoreAsync(AssignFeePayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AssignFeeCommand(payload.MemberId, payload.FeePlanId, payload.StartsOn, payload.EndsOn, payload.CourseId, payload.MembershipId, payload.PayerContactId, payload.ApplyFamilyDiscount), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.fee_assigned", "Fee assigned", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> ReverseCoreAsync(Guid id, ReverseFeePaymentPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReverseFeePaymentCommand(id, payload.Reason, payload.ReversedOn), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.payment_reversed", "Payment reversed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
