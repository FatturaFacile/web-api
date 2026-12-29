// <copyright file="AssociationFeesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.FeeAssignments;
using FatturaFacile.Application.Associations.FeeInstalments;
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

    /// <summary>Lists the instalments (grid protocol).</summary>
    /// <param name="status">The status filter.</param>
    /// <param name="dueBefore">The latest due date.</param>
    /// <param name="memberId">The member filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("instalments", Name = "associations.instalments.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FeeInstalmentListItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Instalments([FromQuery] string? status, [FromQuery(Name = "due_before")] DateOnly? dueBefore, [FromQuery(Name = "member_id")] Guid? memberId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListFeeInstalmentsQuery(GridRequestReader.Read(Request.Query), status, dueBefore, memberId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.instalments_loaded", "Instalments retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates an online payment link for an instalment.</summary>
    /// <param name="id">The instalment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link.</returns>
    [HttpPost("instalments/{id:guid}/payment-link", Name = "associations.instalments.payment-link")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InstalmentPaymentLinkDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> PaymentLink(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateInstalmentPaymentLinkCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.payment_link_created", "Payment link created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Records a payment of an instalment, with its receipt and accounting.</summary>
    /// <param name="id">The instalment.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment.</returns>
    [HttpPost("instalments/{id:guid}/payments", Name = "associations.instalments.payments.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FeePaymentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Pay(Guid id, [FromBody] RecordFeePaymentPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return PayCoreAsync(id, payload, cancellationToken);
    }

    private async Task<IActionResult> PayCoreAsync(Guid id, RecordFeePaymentPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecordFeePaymentCommand(id, payload.Amount, payload.PaidOn, payload.Method, payload.Reference, payload.ReceiptKind), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.payment_recorded", "Payment recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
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
