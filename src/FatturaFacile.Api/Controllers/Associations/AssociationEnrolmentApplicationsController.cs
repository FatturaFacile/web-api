// <copyright file="AssociationEnrolmentApplicationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.Applications;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>Review of enrolment applications.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationEnrolmentApplicationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Lists enrolment applications (grid protocol).</summary>
    /// <param name="status">The status filter.</param>
    /// <param name="formId">The form filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("enrolment-applications", Name = "associations.enrolment-applications.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EnrolmentApplicationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery] string? status, [FromQuery(Name = "form_id")] Guid? formId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListEnrolmentApplicationsQuery(GridRequestReader.Read(Request.Query), status, formId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.applications_loaded", "Applications retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Shows an application with its documents.</summary>
    /// <param name="id">The application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("enrolment-applications/{id:guid}", Name = "associations.enrolment-applications.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<EnrolmentApplicationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEnrolmentApplicationQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.application_loaded", "Application retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Approves an application.</summary>
    /// <param name="id">The application.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("enrolment-applications/{id:guid}/approve", Name = "associations.enrolment-applications.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EnrolmentApplicationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Approve(Guid id, [FromBody] DecideApplicationPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return ApproveCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Rejects an application.</summary>
    /// <param name="id">The application.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("enrolment-applications/{id:guid}/reject", Name = "associations.enrolment-applications.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EnrolmentApplicationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Reject(Guid id, [FromBody] DecideApplicationPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return RejectCoreAsync(id, payload, cancellationToken);
    }

    private async Task<IActionResult> ApproveCoreAsync(Guid id, DecideApplicationPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DecideEnrolmentApplicationCommand(id, Approved: true, payload.Reference, payload.Notes), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.application_approved", "Application approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> RejectCoreAsync(Guid id, DecideApplicationPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DecideEnrolmentApplicationCommand(id, Approved: false, payload.Reference, payload.Notes), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.application_rejected", "Application rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
