// <copyright file="PrivacyBreachesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Privacy.Compliance.Breaches;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The register of personal data breaches (Laravel "PrivacyComplianceController" and "PrivacyOperationsController", module "system"):
/// the 72 hour notification deadline, the containment, the notification of the authority and of the data subjects, and the closure.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/privacy/breaches")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PrivacyBreachesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the privacy endpoints (owners and administrators).
    /// </summary>
    public const string Module = "system";

    /// <summary>
    /// Lists the breaches, most recently discovered first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The breaches.</returns>
    [HttpGet("", Name = "settings.privacy.breaches.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PrivacyDataBreachDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var breaches = await mediator.Send(new ListPrivacyBreachesQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(breaches, await messages.TranslateAsync("privacy.messages.retrieved", "Data retrieved successfully", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Reports a breach, with a notification deadline of 72 hours. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The breach fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The breach.</returns>
    [HttpPost("", Name = "settings.privacy.breaches.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacyDataBreachDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<ReportPrivacyBreachCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReportPrivacyBreachCommand(
            reader.ReadString(body, "title").Value,
            reader.ReadString(body, "severity").Value,
            reader.ReadDate(body, "discovered_at").Value,
            reader.ReadInt(body, "affected_records_count").Value,
            reader.ReadInt(body, "affected_subjects_count").Value,
            reader.ReadString(body, "description").Value,
            reader.ReadStringList(body, "data_categories").Value,
            reader.ReadString(body, "likely_consequences").Value,
            reader.ReadString(body, "mitigation_measures").Value);
        var breach = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(breach, await messages.TranslateAsync("privacy.messages.breach_logged", "Data breach logged with 72-hour FDPIC/GDPR notification deadline", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Gets a breach.
    /// </summary>
    /// <param name="id">The breach identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The breach.</returns>
    [HttpGet("{id:guid}", Name = "settings.privacy.breaches.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PrivacyDataBreachDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var breach = await mediator.Send(new GetPrivacyBreachQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(breach, await messages.TranslateAsync("privacy.messages.retrieved", "Data retrieved successfully", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Marks a breach as contained (status "investigating" only).
    /// </summary>
    /// <param name="id">The breach identifier.</param>
    /// <param name="body">The measures taken (optional).</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The breach.</returns>
    [HttpPost("{id:guid}/contain", Name = "settings.privacy.breaches.contain")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacyDataBreachDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Contain(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body,
        [FromServices] IValidator<ContainPrivacyBreachCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ContainPrivacyBreachCommand(id, reader.ReadString(body, "mitigation_measures").Value);
        var breach = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(breach, await messages.TranslateAsync("privacy.messages.breach_contained", "Breach contained", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Records the notification of the supervisory authority.
    /// </summary>
    /// <param name="id">The breach identifier.</param>
    /// <param name="body">The regulation, the time and the reason of a delay.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The breach.</returns>
    [HttpPost("{id:guid}/notify-authority", Name = "settings.privacy.breaches.notify-authority")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacyDataBreachDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> NotifyAuthority(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body,
        [FromServices] IValidator<NotifyPrivacyBreachAuthorityCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new NotifyPrivacyBreachAuthorityCommand(
            id,
            reader.ReadString(body, "regulation").Value,
            reader.ReadDate(body, "notified_at").Value,
            reader.ReadString(body, "delay_reason").Value);
        var breach = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(breach, await messages.TranslateAsync("privacy.messages.authority_notified", "Authority notification recorded", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Declares that the authority does not need to be notified.
    /// </summary>
    /// <param name="id">The breach identifier.</param>
    /// <param name="body">The reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The breach.</returns>
    [HttpPost("{id:guid}/notification-not-required", Name = "settings.privacy.breaches.notification-not-required")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacyDataBreachDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> NotificationNotRequired(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body,
        [FromServices] IValidator<MarkPrivacyBreachNotificationNotRequiredCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new MarkPrivacyBreachNotificationNotRequiredCommand(id, reader.ReadString(body, "reason").Value);
        var breach = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(breach, await messages.TranslateAsync("privacy.messages.notification_decision_recorded", "Decision recorded", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Records the notification of the data subjects.
    /// </summary>
    /// <param name="id">The breach identifier.</param>
    /// <param name="body">The time of the notification (optional).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The breach.</returns>
    [HttpPost("{id:guid}/notify-subjects", Name = "settings.privacy.breaches.notify-subjects")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacyDataBreachDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> NotifySubjects(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new NotifyPrivacyBreachSubjectsCommand(id, reader.ReadDate(body, "notified_at").Value);
        var breach = await mediator.Send(await reader.EnsureTypesAsync(command, new InlineValidator<NotifyPrivacyBreachSubjectsCommand>(), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(breach, await messages.TranslateAsync("privacy.messages.subjects_notified", "Data subject notification recorded", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Closes a breach once the required notifications are done.
    /// </summary>
    /// <param name="id">The breach identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The breach.</returns>
    [HttpPost("{id:guid}/close", Name = "settings.privacy.breaches.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacyDataBreachDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, CancellationToken cancellationToken)
    {
        var breach = await mediator.Send(new ClosePrivacyBreachCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(breach, await messages.TranslateAsync("privacy.messages.breach_closed", "Breach closed", cancellationToken).ConfigureAwait(false)));
    }
}
