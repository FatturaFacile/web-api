// <copyright file="CustomerSatisfactionController.cs" company="Fattura Facile">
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
/// Survey rules, reported events and the dispatch monitor of customer satisfaction, module "customer_satisfaction".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/customer-satisfaction")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomerSatisfactionController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "customer_satisfaction";

    /// <summary>The codes, scales and team members of the module.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("lookups", Name = "customer-satisfaction.lookups")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SurveyLookupsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Lookups(CancellationToken cancellationToken)
    {
        var lookups = await mediator.Send(new GetSurveyLookupsQuery(), cancellationToken).ConfigureAwait(false);
        return await OkAsync(lookups, "loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the survey rules.</summary>
    /// <param name="search">Part of the name or code.</param>
    /// <param name="surveyType">Instrument filter.</param>
    /// <param name="triggerEvent">Event filter.</param>
    /// <param name="isActive">Active filter.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size, at most 100.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("templates", Name = "customer-satisfaction.templates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SurveyTemplateDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Templates(
        [FromQuery(Name = "q")] string? search,
        [FromQuery(Name = "survey_type")] string? surveyType,
        [FromQuery(Name = "trigger_event")] string? triggerEvent,
        [FromQuery(Name = "is_active")] bool? isActive,
        [FromQuery] string? page,
        [FromQuery(Name = "per_page")] string? perPage,
        CancellationToken cancellationToken)
    {
        var query = new ListSurveyTemplatesQuery(search, surveyType, triggerEvent, isActive, PageOf(page), SizeOf(perPage, 50));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("listed", "Records retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result, message));
    }

    /// <summary>One survey rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("templates/{id:guid}", Name = "customer-satisfaction.templates.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SurveyTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Template(Guid id, CancellationToken cancellationToken)
    {
        var template = await mediator.Send(new GetSurveyTemplateQuery(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(template, "loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a survey rule.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("templates", Name = "customer-satisfaction.templates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SurveyTemplateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreTemplate(
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveSurveyTemplateCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await SurveyPayload.TemplateAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var template = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("saved", "Saved successfully.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(template, message));
    }

    /// <summary>Changes the named fields of a survey rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("templates/{id:guid}", Name = "customer-satisfaction.templates.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SurveyTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateTemplate(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveSurveyTemplateCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await SurveyPayload.TemplateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var template = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await OkAsync(template, "saved", "Saved successfully.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a survey rule; its invitations are kept.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("templates/{id:guid}", Name = "customer-satisfaction.templates.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<bool>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyTemplate(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await mediator.Send(new DeleteSurveyTemplateCommand(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(deleted, "deleted", "Deleted successfully.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Installs the stock NPS, CSAT and CES rules missing in the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("templates/install-defaults", Name = "customer-satisfaction.templates.install-defaults")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SurveyDefaultsResultDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> InstallDefaults(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new InstallDefaultSurveyTemplatesCommand(), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "defaults_installed", "The stock survey templates were installed.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reports an ERP event that may trigger a survey; the data is null when no rule matches.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("triggers", Name = "customer-satisfaction.triggers.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SurveyDispatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Trigger(
        [FromBody] JsonElement body,
        [FromServices] IValidator<TriggerSurveyCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await SurveyPayload.TriggerAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return result.Dispatch is null
            ? await OkAsync(result.Dispatch, "no_matching_rule", "No active survey rule matches this event.", cancellationToken).ConfigureAwait(false)
            : await OkAsync(result.Dispatch, "dispatch_recorded", "The survey dispatch was recorded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the invitations.</summary>
    /// <param name="status">Status filter.</param>
    /// <param name="triggerEvent">Event filter.</param>
    /// <param name="customerId">Customer filter.</param>
    /// <param name="surveyType">Instrument filter.</param>
    /// <param name="from">First day of creation.</param>
    /// <param name="to">Last day of creation.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size, at most 100.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("dispatches", Name = "customer-satisfaction.dispatches.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SurveyDispatchDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Dispatches(
        [FromQuery(Name = "dispatch_status")] string? status,
        [FromQuery(Name = "trigger_event")] string? triggerEvent,
        [FromQuery(Name = "customer_id")] Guid? customerId,
        [FromQuery(Name = "survey_type")] string? surveyType,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] string? page,
        [FromQuery(Name = "per_page")] string? perPage,
        CancellationToken cancellationToken)
    {
        var query = new ListSurveyDispatchesQuery
        {
            Status = status,
            TriggerEvent = triggerEvent,
            CustomerId = customerId,
            SurveyType = surveyType,
            From = from,
            To = to,
            Page = PageOf(page),
            PerPage = SizeOf(perPage, 25),
        };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("listed", "Records retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result, message));
    }

    /// <summary>One invitation.</summary>
    /// <param name="id">The invitation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("dispatches/{id:guid}", Name = "customer-satisfaction.dispatches.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SurveyDispatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowDispatch(Guid id, CancellationToken cancellationToken)
    {
        var dispatch = await mediator.Send(new GetSurveyDispatchQuery(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(dispatch, "loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sends the due invitations now; the scheduler does it every five minutes.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("dispatches/process", Name = "customer-satisfaction.dispatches.process")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SurveyProcessResultDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Process(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ProcessSurveyDispatchesCommand(), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "dispatches_processed", "The due survey invitations were processed.", cancellationToken).ConfigureAwait(false);
    }

    private static int PageOf(string? page) =>
        int.TryParse(page, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? Math.Max(1, value) : 1;

    private static int SizeOf(string? perPage, int fallback) =>
        int.TryParse(perPage, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? Math.Clamp(value, 1, 100) : fallback;

    private Task<string> MessageAsync(string key, string english, CancellationToken cancellationToken) =>
        messages.TranslateAsync("customer_satisfaction.messages." + key, english, cancellationToken);

    private async Task<IActionResult> OkAsync<T>(T? data, string key, string english, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(data, await MessageAsync(key, english, cancellationToken).ConfigureAwait(false)));
}
