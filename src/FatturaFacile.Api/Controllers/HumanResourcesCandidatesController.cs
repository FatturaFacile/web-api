// <copyright file="HumanResourcesCandidatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.HumanResources;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.HumanResources.Recruiting;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The candidate applications of the recruiting module: listing and entering applications, the CV, moving along the pipeline, the privacy consent and erasure,
/// hiring, the interview scorecards and the job offers. Reading needs access to the human resources module; changing needs write access.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hr/recruiting")]
[Produces("application/json")]
[RequireTenantContext]
[Authorize]
public sealed class HumanResourcesCandidatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";
    private const int ApplicationsPerPage = 15;

    /// <summary>Lists the candidate applications, latest first. Query: "job_opening_id", "stage", "search" (name, e-mail or reference), "consent_expiring_within_days".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("applications", Name = "hr.recruiting.applications.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CandidateCardDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(
            new ListCandidateApplicationsQuery(GridRequestReader.Read(Request.Query, ApplicationsPerPage), query.ReadGuid("job_opening_id"), query.ReadText("stage"), query.ReadText("search"), query.ReadInt("consent_expiring_within_days")),
            cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("hr.message.candidate_applications", "Candidate applications", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Enters an application on behalf of a candidate (multipart form, with an optional CV of at most 5 MB). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="cv">The CV, a pdf, doc or docx file.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("applications", Name = "hr.recruiting.applications.store")]
    [Consumes("multipart/form-data")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CandidateApplicationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "The API protects state changing requests with the CSRF middleware.")]
    public async Task<IActionResult> Store([FromForm(Name = "cv")] IFormFile? cv, [FromServices] IValidator<CreateCandidateApplicationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrCandidatePayload.CreateAsync(cv, Request.Form, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.candidate_application_saved", "Candidate application saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows a candidate application with its history, consent, CV and current offer.</summary>
    /// <param name="id">The application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("applications/{id:guid}", Name = "hr.recruiting.applications.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CandidateApplicationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCandidateApplicationQuery(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.candidate_application", "Candidate application", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes the internal notes and the phone number that were sent. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The application.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPatch("applications/{id:guid}", Name = "hr.recruiting.applications.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CandidateApplicationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCandidateApplicationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrCandidatePayload.UpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.candidate_application_saved", "Candidate application saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Downloads the CV of a candidate; it is not found when there is none or the candidate was anonymized.</summary>
    /// <param name="id">The application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("applications/{id:guid}/cv", Name = "hr.recruiting.applications.cv")]
    [Produces("application/octet-stream")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cv(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetCandidateCvQuery(id), cancellationToken).ConfigureAwait(false);
        return this.HrFile(file, inline: false);
    }

    /// <summary>Queues the stored CV for parsing again. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("applications/{id:guid}/reparse-cv", Name = "hr.recruiting.applications.reparse-cv")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CandidateApplicationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ReparseCv(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReparseCandidateCvCommand(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.candidate_application_saved", "Candidate application saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Moves an application to a pipeline stage or to another position of its column; rejecting needs a reason code. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The application.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("applications/{id:guid}/move", Name = "hr.recruiting.applications.move")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CandidateApplicationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Move(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<MoveCandidateApplicationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrCandidatePayload.MoveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.candidate_application_moved", "Candidate application moved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Extends the privacy consent of a candidate by 6 or 12 months from now. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The application.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("applications/{id:guid}/extend-consent", Name = "hr.recruiting.applications.extend-consent")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CandidateApplicationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExtendConsent(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ExtendCandidateConsentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrCandidatePayload.ConsentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.candidate_consent_extended", "Consent extended", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Erases the personal data of a candidate for good; a hired candidate cannot be anonymized. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("applications/{id:guid}/anonymize", Name = "hr.recruiting.applications.anonymize")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CandidateApplicationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Anonymize(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AnonymizeCandidateApplicationCommand(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.candidate_anonymized", "Candidate anonymized", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Hires a candidate whose offer was signed: creates the employee and optionally starts the onboarding. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The application.</param>
    /// <param name="body">The request body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("applications/{id:guid}/hire", Name = "hr.recruiting.applications.hire")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CandidateHireDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Hire(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<HireCandidateApplicationCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await HrCandidatePayload.HireAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.candidate_hired", "Candidate hired", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the interview scorecards of an application, oldest first.</summary>
    /// <param name="id">The application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("applications/{id:guid}/scorecards", Name = "hr.recruiting.applications.scorecards.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InterviewScorecardDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Scorecards(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListInterviewScorecardsQuery(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.interview_scorecards", "Interview scorecards", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Submits the scorecard of the signed in interviewer: 201 for a new one, 200 when it replaced the scorecard of the same stage. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The application.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("applications/{id:guid}/scorecards", Name = "hr.recruiting.applications.scorecards.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InterviewScorecardDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<InterviewScorecardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SubmitScorecard(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SubmitInterviewScorecardCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrCandidatePayload.ScorecardAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return result.Created
            ? await CreatedAsync(result.Scorecard, "hr.message.interview_scorecard_saved", "Interview scorecard saved", cancellationToken).ConfigureAwait(false)
            : await SucceededAsync(result.Scorecard, "hr.message.interview_scorecard_saved", "Interview scorecard saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows the current job offer of an application; the data is null when there is none.</summary>
    /// <param name="id">The application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("applications/{id:guid}/offer", Name = "hr.recruiting.applications.offer.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<JobOfferDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Offer(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCandidateOfferQuery(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.job_offer", "Job offer", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Writes the offer letter and, unless "send" is false, sends it; the application moves to the offer stage. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The application.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("applications/{id:guid}/offer", Name = "hr.recruiting.applications.offer.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JobOfferDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreOffer(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateCandidateOfferCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrCandidatePayload.OfferAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.job_offer_saved", "Job offer saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records that the candidate declined a job offer; an offer declined already stays as it is. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The offer.</param>
    /// <param name="body">The request body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("offers/{id:guid}/decline", Name = "hr.recruiting.offers.decline")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JobOfferDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DeclineOffer(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<DeclineJobOfferCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await HrCandidatePayload.DeclineAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.job_offer_declined", "Job offer declined", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> SucceededAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> CreatedAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
