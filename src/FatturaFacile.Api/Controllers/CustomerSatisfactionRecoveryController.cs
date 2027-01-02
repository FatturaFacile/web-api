// <copyright file="CustomerSatisfactionRecoveryController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CustomerSatisfaction;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.CustomerSatisfaction;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The survey answers and the recovery cases of detractors, module "customer_satisfaction".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/customer-satisfaction")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomerSatisfactionRecoveryController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "customer_satisfaction";

    /// <summary>Lists the answers, newest first.</summary>
    /// <param name="search">Part of the comment.</param>
    /// <param name="surveyType">Instrument filter.</param>
    /// <param name="isDetractor">Detractor filter.</param>
    /// <param name="customerId">Customer filter.</param>
    /// <param name="departmentCode">Department filter.</param>
    /// <param name="technicianId">Technician filter.</param>
    /// <param name="productLineCode">Product line filter.</param>
    /// <param name="branchCode">Branch filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("responses", Name = "customer-satisfaction.responses.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SurveyResponseDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Responses(
        [FromQuery(Name = "q")] string? search,
        [FromQuery(Name = "survey_type")] string? surveyType,
        [FromQuery(Name = "is_detractor")] string? isDetractor,
        [FromQuery(Name = "customer_id")] Guid? customerId,
        [FromQuery(Name = "department_code")] string? departmentCode,
        [FromQuery(Name = "technician_id")] Guid? technicianId,
        [FromQuery(Name = "product_line_code")] string? productLineCode,
        [FromQuery(Name = "branch_code")] string? branchCode,
        CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new ListSurveyResponsesQuery
        {
            Search = search,
            SurveyType = surveyType,
            IsDetractor = FlagOf(isDetractor),
            CustomerId = customerId,
            DepartmentCode = departmentCode,
            TechnicianId = technicianId,
            ProductLineCode = productLineCode,
            BranchCode = branchCode,
            From = DayOf(reader.ReadText("from")),
            To = DayOf(reader.ReadText("to")),
            Page = PageOf(reader.ReadText("page")),
            PerPage = SizeOf(reader.ReadText("per_page")),
        };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("listed", "Records retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result, message));
    }

    /// <summary>One answer.</summary>
    /// <param name="id">The answer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("responses/{id:guid}", Name = "customer-satisfaction.responses.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SurveyResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowResponse(Guid id, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(new GetSurveyResponseQuery(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(response, "loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The voice note of an answer.</summary>
    /// <param name="id">The answer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The audio.</returns>
    [HttpGet("responses/{id:guid}/voice", Name = "customer-satisfaction.responses.voice")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Voice(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetSurveyVoiceQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType);
    }

    /// <summary>The recovery queue, most urgent first.</summary>
    /// <param name="status">Status filter.</param>
    /// <param name="openOnly">Only the cases not yet resolved or closed.</param>
    /// <param name="priority">Priority filter.</param>
    /// <param name="customerId">Customer filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("recovery-cases", Name = "customer-satisfaction.recovery-cases.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RecoveryCaseDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Cases(
        [FromQuery] string? status,
        [FromQuery(Name = "open_only")] string? openOnly,
        [FromQuery] string? priority,
        [FromQuery(Name = "customer_id")] Guid? customerId,
        CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new ListRecoveryCasesQuery(status, FlagOf(openOnly) ?? false, priority, customerId, PageOf(reader.ReadText("page")), SizeOf(reader.ReadText("per_page")));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("listed", "Records retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result, message));
    }

    /// <summary>One recovery case.</summary>
    /// <param name="id">The case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("recovery-cases/{id:guid}", Name = "customer-satisfaction.recovery-cases.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RecoveryCaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowCase(Guid id, CancellationToken cancellationToken)
    {
        var found = await mediator.Send(new GetRecoveryCaseQuery(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(found, "loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Moves a case to another status.</summary>
    /// <param name="id">The case.</param>
    /// <param name="body">Status, root cause and resolution.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("recovery-cases/{id:guid}/transition", Name = "customer-satisfaction.recovery-cases.transition")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecoveryCaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transition(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<TransitionRecoveryCaseCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await SurveyPayload.TransitionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var updated = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await OkAsync(updated, "saved", "Record saved successfully.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sets the owners of a case.</summary>
    /// <param name="id">The case.</param>
    /// <param name="body">Account manager and support lead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("recovery-cases/{id:guid}/assign", Name = "customer-satisfaction.recovery-cases.assign")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecoveryCaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Assign(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var updated = await mediator.Send(SurveyPayload.Assign(id, body), cancellationToken).ConfigureAwait(false);
        return await OkAsync(updated, "saved", "Record saved successfully.", cancellationToken).ConfigureAwait(false);
    }

    private static bool? FlagOf(string? value) => value switch
    {
        "1" or "true" => true,
        "0" or "false" => false,
        _ => null,
    };

    private static DateOnly? DayOf(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    private static int PageOf(string? page) =>
        int.TryParse(page, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? Math.Max(1, value) : 1;

    private static int SizeOf(string? perPage) =>
        int.TryParse(perPage, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? Math.Clamp(value, 1, 100) : 25;

    private Task<string> MessageAsync(string key, string english, CancellationToken cancellationToken) =>
        messages.TranslateAsync("customer_satisfaction.messages." + key, english, cancellationToken);

    private async Task<IActionResult> OkAsync<T>(T? data, string key, string english, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(data, await MessageAsync(key, english, cancellationToken).ConfigureAwait(false)));
}
