// <copyright file="HumanResourcesOffboardingController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.HumanResources.Offboarding;
using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The offboarding of the employees who leave: templates (lists of tasks, each due some days after the termination date), checklists
/// built from them, their tasks and the exit interviews. Reading needs access to the human resources module; changing needs write access.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hr")]
[Produces("application/json")]
[RequireTenantContext]
[Authorize]
public sealed class HumanResourcesOffboardingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";
    private const int PerPage = 100;

    /// <summary>Lists the offboarding templates by name.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("offboarding-templates", Name = "hr.offboarding-templates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OnboardingTemplateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Templates(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListOffboardingTemplatesQuery(GridRequestReader.Read(Request.Query, PerPage)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.offboarding_templates", "Offboarding templates", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a list of offboarding tasks; a task of code "asset_return" is repeated for each asset of the leaving employee. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("offboarding-templates", Name = "hr.offboarding-templates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OnboardingTemplateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreTemplate([FromBody] JsonElement body, [FromServices] IValidator<CreateOffboardingTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrOffboardingPayload.TemplateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.offboarding_template_saved", "Offboarding template saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes the name or the tasks of an offboarding template; checklists already started keep their tasks.</summary>
    /// <param name="id">The template.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("offboarding-templates/{id:guid}", Name = "hr.offboarding-templates.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OnboardingTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateTemplate(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateOffboardingTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrOffboardingPayload.TemplateChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.offboarding_template_saved", "Offboarding template saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes an offboarding template; checklists already started are not affected.</summary>
    /// <param name="id">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("offboarding-templates/{id:guid}", Name = "hr.offboarding-templates.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyTemplate(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteOffboardingTemplateCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the offboarding checklists with their tasks, latest first. Query: "employee_id", and "status" open or completed.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("offboarding-checklists", Name = "hr.offboarding-checklists.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OffboardingChecklistDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Checklists(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(new ListOffboardingChecklistsQuery(GridRequestReader.Read(Request.Query), query.ReadGuid("employee_id"), query.ReadText("status")), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.offboarding_checklists", "Offboarding checklists", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Starts the offboarding of an employee who has left: the tasks come from the template (the oldest one when "template_id" is not
    /// sent) and fall due relative to the termination date. An employee who has not left, or has an open offboarding, answers 422.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("offboarding-checklists", Name = "hr.offboarding-checklists.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OffboardingChecklistDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StartChecklist([FromBody] JsonElement body, [FromServices] IValidator<StartOffboardingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrOffboardingPayload.StartAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.offboarding_checklist_started", "Offboarding started", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows an offboarding checklist with its tasks.</summary>
    /// <param name="id">The checklist.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("offboarding-checklists/{id:guid}", Name = "hr.offboarding-checklists.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<OffboardingChecklistDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowChecklist(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOffboardingChecklistQuery(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.offboarding_checklist", "Offboarding checklist", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Marks an offboarding task done; the checklist is complete when no task is left open. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("offboarding-tasks/{id:guid}/complete", Name = "hr.offboarding-tasks.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OnboardingTaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CompleteTask(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CompleteOffboardingTaskCommand(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.offboarding_task_completed", "Offboarding task completed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the reasons an employee can leave for, each marked voluntary or not.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("exit-reason-codes", Name = "hr.exit-reason-codes.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExitReasonCodeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ReasonCodes(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListExitReasonCodesQuery(), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.exit_reason_codes", "Exit reasons", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the exit interviews, latest first; the feedback is stored protected and shown in the clear. Query: "employee_id" and "reason_code".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("exit-interviews", Name = "hr.exit-interviews.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExitInterviewDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Interviews(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(new ListExitInterviewsQuery(GridRequestReader.Read(Request.Query), query.ReadGuid("employee_id"), query.ReadText("reason_code")), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.exit_interviews", "Exit interviews", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Records the exit interview of an employee who has left (one per employee: recording it again replaces the values sent) and
    /// marks the exit_interview task of the open offboarding done. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("exit-interviews", Name = "hr.exit-interviews.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExitInterviewDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreInterview([FromBody] JsonElement body, [FromServices] IValidator<RecordExitInterviewCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrOffboardingPayload.InterviewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.exit_interview_saved", "Exit interview saved", cancellationToken).ConfigureAwait(false);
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
