// <copyright file="AssociationPrivacyController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.Privacy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The data protection records of the association: processing activities, consents, the register and the letters of appointment.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/privacy")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationPrivacyController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    private static readonly string[] Truthy = ["1", "true", "on", "yes"];

    /// <summary>Lists the processing activities (grid protocol).</summary>
    /// <param name="current">Only the versions in force.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("activities", Name = "associations.privacy.activities.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ProcessingActivityDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Activities([FromQuery] string? current, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListProcessingActivitiesQuery(GridRequestReader.Read(Request.Query), Truthy.Contains(current, StringComparer.Ordinal)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.processing_activities_loaded", "Processing activities retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Describes a processing activity as a draft.</summary>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("activities", Name = "associations.privacy.activities.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProcessingActivityDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> StoreActivity([FromBody] SaveAssociationProcessingActivityPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return StoreActivityCoreAsync(payload, cancellationToken);
    }

    /// <summary>Changes a draft; a final version is frozen.</summary>
    /// <param name="id">The version.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("activities/{id:guid}", Name = "associations.privacy.activities.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProcessingActivityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> UpdateActivity(Guid id, [FromBody] SaveAssociationProcessingActivityPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return UpdateActivityCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Freezes a draft; the previous final version becomes superseded.</summary>
    /// <param name="id">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("activities/{id:guid}/finalize", Name = "associations.privacy.activities.finalize")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProcessingActivityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Finalize(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new FinalizeProcessingActivityCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.processing_activity_finalized", "Processing activity finalized", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Starts a new draft version.</summary>
    /// <param name="id">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("activities/{id:guid}/versions", Name = "associations.privacy.activities.versions")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProcessingActivityDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> NewVersion(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateProcessingActivityVersionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.processing_activity_versioned", "New version created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>The privacy notice of an activity, a template to validate.</summary>
    /// <param name="id">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("activities/{id:guid}/notice", Name = "associations.privacy.activities.notice")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<GeneratedPrivacyDocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Notice(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPrivacyNoticeQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.privacy_notice_loaded", "Privacy notice retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The privacy notice as PDF.</summary>
    /// <param name="id">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("activities/{id:guid}/notice/pdf", Name = "associations.privacy.activities.notice.pdf")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> NoticePdf(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExportPrivacyNoticePdfQuery(id), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    /// <summary>Lists the consents (grid protocol).</summary>
    /// <param name="memberId">Only this person.</param>
    /// <param name="activityId">Only this activity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("consents", Name = "associations.privacy.consents.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConsentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Consents([FromQuery(Name = "member_id")] Guid? memberId, [FromQuery(Name = "activity_id")] Guid? activityId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListConsentsQuery(GridRequestReader.Read(Request.Query), memberId, activityId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.consents_loaded", "Consents retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Records a consent with the proof of how it was given.</summary>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [RedactStoredResponse("proof")]
    [HttpPost("consents", Name = "associations.privacy.consents.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> RecordConsent([FromBody] RecordAssociationConsentPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return RecordConsentCoreAsync(payload, cancellationToken);
    }

    /// <summary>Records the withdrawal of a consent.</summary>
    /// <param name="id">The consent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [RedactStoredResponse("proof")]
    [HttpPost("consents/{id:guid}/withdraw", Name = "associations.privacy.consents.withdraw")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> WithdrawConsent(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new WithdrawConsentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.consent_withdrawn", "Consent withdrawn", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The register of the processing activities in force.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("register", Name = "associations.privacy.register")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ProcessingRegisterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Register(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProcessingRegisterQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.processing_register_loaded", "Processing register retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The register as CSV.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("register/csv", Name = "associations.privacy.register.csv")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> RegisterCsv(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExportProcessingRegisterCsvQuery(), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    /// <summary>The register as PDF.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("register/pdf", Name = "associations.privacy.register.pdf")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> RegisterPdf(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExportProcessingRegisterPdfQuery(), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    /// <summary>The letter of appointment of a processor, a data protection officer or an authorized person.</summary>
    /// <param name="id">The appointed subject.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("subjects/{id:guid}/appointment", Name = "associations.privacy.subjects.appointment")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Appointment(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAppointmentPdfQuery(id), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    private async Task<IActionResult> StoreActivityCoreAsync(SaveAssociationProcessingActivityPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateProcessingActivityCommand(payload.ToFields()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.processing_activity_created", "Processing activity created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> UpdateActivityCoreAsync(Guid id, SaveAssociationProcessingActivityPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateProcessingActivityCommand(id, payload.ToFields()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.processing_activity_updated", "Processing activity updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> RecordConsentCoreAsync(RecordAssociationConsentPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecordConsentCommand(payload.MemberId, payload.ContactId, payload.ActivityId, payload.Purpose, payload.Method, payload.TextVersion, payload.Proof, payload.GivenAt), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.consent_recorded", "Consent recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
