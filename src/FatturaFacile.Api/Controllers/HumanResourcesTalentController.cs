// <copyright file="HumanResourcesTalentController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.HumanResources.Talent;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Teams, performance reviews, training courses and records and certifications. Reading needs access to the human resources
/// module; changing needs write access. Training and review numbers are generated, completing a training issues its certificate.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hr")]
[Produces("application/json")]
[RequireTenantContext]
[Authorize]
public sealed class HumanResourcesTalentController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";
    private const int PerPage = 200;

    /// <summary>Lists the teams of the company by name.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("teams", Name = "hr.teams.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TeamDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Teams(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTeamsQuery(GridRequestReader.Read(Request.Query, PerPage)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.teams", "Teams", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the performance reviews, latest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("performance-reviews", Name = "hr.performance-reviews.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PerformanceReviewDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Reviews(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPerformanceReviewsQuery(GridRequestReader.Read(Request.Query, PerPage)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.performance_reviews", "Performance reviews", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Submits the review of an employee: the overall rating weighs the goals score 60% and the competencies score 40%. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("performance-reviews", Name = "hr.performance-reviews.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PerformanceReviewDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SubmitReview([FromBody] JsonElement body, [FromServices] IValidator<SubmitPerformanceReviewCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTalentPayload.ReviewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.performance_review_saved", "Performance review saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Completes a performance review, which unlocks it. A review that is completed already answers 409.</summary>
    /// <param name="id">The review.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("performance-reviews/{id:guid}/complete", Name = "hr.performance-reviews.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PerformanceReviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CompleteReview(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CompletePerformanceReviewCommand(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.performance_review_completed", "Performance review completed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the training courses by code.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("training-courses", Name = "hr.training-courses.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TrainingCourseDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Courses(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTrainingCoursesQuery(GridRequestReader.Read(Request.Query, PerPage)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.training_courses", "Training courses", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a training course. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("training-courses", Name = "hr.training-courses.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TrainingCourseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreCourse([FromBody] JsonElement body, [FromServices] IValidator<CreateTrainingCourseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTalentPayload.CourseAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.training_course_saved", "Training course saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the training records, latest assignment first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("training-records", Name = "hr.training-records.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TrainingRecordDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Records(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTrainingRecordsQuery(GridRequestReader.Read(Request.Query, PerPage)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.training_records", "Training records", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Assigns an active course to an employee; the cost is the cost of the course unless "override_cost" is sent. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("training-records", Name = "hr.training-records.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TrainingRecordDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AssignTraining([FromBody] JsonElement body, [FromServices] IValidator<AssignTrainingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTalentPayload.AssignAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.training_assigned", "Training assigned", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Completes a training with its final score (100 when left out) and issues its certificate. A training that is completed already answers 409.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("training-records/{id:guid}/complete", Name = "hr.training-records.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TrainingRecordDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CompleteTraining(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<CompleteTrainingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTalentPayload.CompleteAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.training_completed", "Training completed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the certifications by expiry date.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("certifications", Name = "hr.certifications.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CertificationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Certifications(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCertificationsQuery(GridRequestReader.Read(Request.Query, PerPage)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.certifications", "Certifications", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Marks the certifications that expire within "within_days" (30 when left out) as expiring soon, and the ones past their date as expired, and counts the alerts raised.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("certifications/scan-expiring", Name = "hr.certifications.scan-expiring")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CertificationScanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ScanExpiring([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ScanExpiringCertificationsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTalentPayload.ScanAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.certifications_scanned", "Certifications scanned", cancellationToken).ConfigureAwait(false);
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
