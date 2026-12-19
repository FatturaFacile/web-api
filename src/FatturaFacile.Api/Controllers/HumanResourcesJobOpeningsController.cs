// <copyright file="HumanResourcesJobOpeningsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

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
/// The job openings of the recruiting module: the openings with their texts by language, publishing and closing, the recruiting board,
/// the careers and pipeline settings and the signature of a job offer. Reading needs access to the human resources module; changing needs write access.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hr/recruiting")]
[Produces("application/json")]
[RequireTenantContext]
[Authorize]
public sealed class HumanResourcesJobOpeningsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";
    private const int OpeningsPerPage = 15;

    /// <summary>Lists the job openings with their application count, latest first. Query: "status", "department_id", "search".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("job-openings", Name = "hr.recruiting.job-openings.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<JobOpeningDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(new ListJobOpeningsQuery(GridRequestReader.Read(Request.Query, OpeningsPerPage), query.ReadText("status"), query.ReadGuid("department_id"), query.ReadText("search")), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("hr.message.job_openings", "Job openings", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a job opening as a draft for a position with vacant headcount. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("job-openings", Name = "hr.recruiting.job-openings.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JobOpeningDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateJobOpeningCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrOpeningPayload.CreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.job_opening_saved", "Job opening saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows a job opening with its position, department and application count.</summary>
    /// <param name="id">The opening.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("job-openings/{id:guid}", Name = "hr.recruiting.job-openings.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<JobOpeningDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetJobOpeningQuery(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.job_opening", "Job opening", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes the fields of a job opening that were sent; the texts of a language are replaced as a whole. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The opening.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("job-openings/{id:guid}", Name = "hr.recruiting.job-openings.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JobOpeningDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateJobOpeningCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrOpeningPayload.UpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.job_opening_saved", "Job opening saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Publishes a job opening on the careers page, or for internal candidates only when "internal_only" is true. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The opening.</param>
    /// <param name="body">The request body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("job-openings/{id:guid}/publish", Name = "hr.recruiting.job-openings.publish")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JobOpeningDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Publish(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<PublishJobOpeningCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await HrOpeningPayload.PublishAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.job_opening_published", "Job opening published", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Closes a job opening as "filled" or "cancelled". Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The opening.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("job-openings/{id:guid}/close", Name = "hr.recruiting.job-openings.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JobOpeningDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CloseJobOpeningCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrOpeningPayload.CloseAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.job_opening_closed", "Job opening closed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows the board of a job opening: its applications grouped by pipeline stage. Query: "search" (candidate name or e-mail).</summary>
    /// <param name="id">The opening.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("job-openings/{id:guid}/board", Name = "hr.recruiting.job-openings.board")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<JobOpeningBoardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Board(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetJobOpeningBoardQuery(id, new QueryReader(Request.Query).ReadText("search")), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.job_opening_board", "Job opening board", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows the careers page, retention and pipeline settings; a company that never saved any gets the defaults.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("settings", Name = "hr.recruiting.settings.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RecruitingConfigurationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Settings(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRecruitingConfigurationQuery(), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.recruiting_configuration", "Recruiting settings", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes the careers page, the retention months (6 or 12) and the pipeline stages that were sent. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("settings", Name = "hr.recruiting.settings.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecruitingConfigurationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateSettings([FromBody] JsonElement body, [FromServices] IValidator<UpdateRecruitingConfigurationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrOpeningPayload.ConfigurationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.recruiting_configuration_saved", "Recruiting settings saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records that the candidate signed the job offer; an offer signed already stays as it is. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The offer.</param>
    /// <param name="body">The request body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("offers/{id:guid}/mark-signed", Name = "hr.recruiting.offers.mark-signed")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JobOfferDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MarkSigned(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<MarkJobOfferSignedCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await HrOpeningPayload.SignedAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.job_offer_signed", "Job offer signed", cancellationToken).ConfigureAwait(false);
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
