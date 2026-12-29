// <copyright file="ChildcareChildRecordsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Childcare;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Childcare;

/// <summary>The persons, plans and fees of a child.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/childcare")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ChildcareChildRecordsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "childcare";

    /// <summary>Adds a guardian, relative or authorised pick-up person.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="command">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("children/{id:guid}/reference-persons", Name = "childcare.children.reference-persons.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChildcareReferencePersonDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> StoreReferencePerson(Guid id, [FromBody] AddChildcareReferencePersonCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return StoreReferencePersonCoreAsync(id, command, cancellationToken);
    }

    /// <summary>Sets the planned days, times and meals of a child from a date on.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="command">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("children/{id:guid}/weekly-plans", Name = "childcare.children.weekly-plans.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChildcareWeeklyPlanDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> StoreWeeklyPlan(Guid id, [FromBody] AddChildcareWeeklyPlanCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return StoreWeeklyPlanCoreAsync(id, command, cancellationToken);
    }

    /// <summary>Assigns a fee plan to a child for a period.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="command">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("children/{id:guid}/fees", Name = "childcare.children.fees.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChildcareChildFeeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> StoreFee(Guid id, [FromBody] AssignChildcareChildFeeCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return StoreFeeCoreAsync(id, command, cancellationToken);
    }

    /// <summary>Mails a guardian a personal link to the family portal; earlier links stop working.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("reference-persons/{id:guid}/portal-access", Name = "childcare.reference-persons.portal-access")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> IssuePortalAccess(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new IssueChildcareFamilyAccessCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.portal_access_sent", "Link sent", cancellationToken).ConfigureAwait(false);
        return Accepted(ApiResponse.Success<object?>(data: null, message));
    }

    private async Task<IActionResult> StoreReferencePersonCoreAsync(Guid id, AddChildcareReferencePersonCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command with { ChildId = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.reference_person_created", "Reference person added", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> StoreWeeklyPlanCoreAsync(Guid id, AddChildcareWeeklyPlanCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command with { ChildId = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.weekly_plan_created", "Weekly plan set", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> StoreFeeCoreAsync(Guid id, AssignChildcareChildFeeCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command with { ChildId = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.child_fee_created", "Fee plan assigned", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
