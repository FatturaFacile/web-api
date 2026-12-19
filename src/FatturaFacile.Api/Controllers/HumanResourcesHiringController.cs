// <copyright file="HumanResourcesHiringController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.HumanResources;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.Recruiting;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The hiring of the human resources module: job postings, the pipeline stages, the retention of the candidate data and the job
/// applications with their notes, consent, rejection and hire. Reading needs access to the human resources module; changing needs write access.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hr")]
[Produces("application/json")]
[RequireTenantContext]
[Authorize]
public sealed class HumanResourcesHiringController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";
    private const int PostingsPerPage = 200;
    private const int ApplicationsPerPage = 50;

    /// <summary>Lists the job postings, latest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("job-postings", Name = "hr.job-postings.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<JobPostingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Postings(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListJobPostingsQuery(GridRequestReader.Read(Request.Query, PostingsPerPage)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.job_postings", "Job postings", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a job posting, a draft unless "status" is open. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("job-postings", Name = "hr.job-postings.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JobPostingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StorePosting([FromBody] JsonElement body, [FromServices] IValidator<CreateJobPostingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrHiringPayload.PostingAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.job_posting_saved", "Job posting saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Closes a job posting; the applications still in the pipeline get a date they are erased by. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The posting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("job-postings/{id:guid}/close", Name = "hr.job-postings.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JobPostingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ClosePosting(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CloseJobPostingCommand(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.job_posting_closed", "Job posting closed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the stages of the hiring pipeline in order; a company without stages gets the default ones.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("pipeline-stages", Name = "hr.pipeline-stages.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PipelineStageDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Stages(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPipelineStagesQuery(), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.pipeline_stages", "Pipeline stages", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sets the days an ended application is kept (1 to 3650). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("recruiting-settings", Name = "hr.recruiting-settings.save")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecruitingSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveSettings([FromBody] JsonElement body, [FromServices] IValidator<SaveRecruitingSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrHiringPayload.SettingsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.recruiting_settings_saved", "Recruiting settings saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the job applications, latest first. Query: "job_posting_id".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("job-applications", Name = "hr.job-applications.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<JobApplicationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Applications(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(new ListJobApplicationsQuery(GridRequestReader.Read(Request.Query, ApplicationsPerPage), query.ReadGuid("job_posting_id")), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.job_applications", "Job applications", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records the application of a candidate for an open posting; a posting that is not open answers 422. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("job-applications", Name = "hr.job-applications.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JobApplicationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreApplication([FromBody] JsonElement body, [FromServices] IValidator<CreateJobApplicationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrHiringPayload.ApplicationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.job_application_saved", "Job application saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows a job application with its stage history and its interview notes.</summary>
    /// <param name="id">The application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("job-applications/{id:guid}", Name = "hr.job-applications.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<JobApplicationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowApplication(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetJobApplicationQuery(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.job_application", "Job application", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Erases a job application with its history and notes at once (a withdrawn consent or a request for erasure).</summary>
    /// <param name="id">The application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("job-applications/{id:guid}", Name = "hr.job-applications.erase")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EraseApplication(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new EraseJobApplicationCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Moves an application to a stage that does not end it; a decided application or a stage that ends it answers 422. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The application.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("job-applications/{id:guid}/move", Name = "hr.job-applications.move")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JobApplicationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MoveApplication(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<MoveJobApplicationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrHiringPayload.MoveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.job_application_moved", "Job application moved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Adds the note of an interviewer to an application. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The application.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("job-applications/{id:guid}/notes", Name = "hr.job-applications.notes.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InterviewNoteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreNote(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddInterviewNoteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrHiringPayload.NoteAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.interview_note_saved", "Interview note saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Rejects an application: it takes the rejected stage and a date it is erased by. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("job-applications/{id:guid}/reject", Name = "hr.job-applications.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JobApplicationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RejectApplication(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RejectJobApplicationCommand(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.job_application_rejected", "Job application rejected", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records the consent of a candidate to stay in the pool until a later day; it never shortens the retention. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The application.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("job-applications/{id:guid}/consent", Name = "hr.job-applications.consent")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JobApplicationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RecordConsent(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordApplicationConsentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrHiringPayload.ConsentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.job_application_consent", "Consent recorded", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Hires the candidate as an employee (the ordinary hire), closes the application and starts the onboarding when a template is sent. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The application.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("job-applications/{id:guid}/hire", Name = "hr.job-applications.hire")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<HiredEmployeeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> HireApplication(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<HireJobApplicationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrHiringPayload.HireAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.job_application_hired", "Candidate hired", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> ListedAsync<T>(GridResult<T> result, string key, string fallback, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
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
