// <copyright file="AlertsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Operations.Alerts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Operational and fiscal alerts of the active tenant (Laravel "AlertController", module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/alerts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AlertsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the alerts.
    /// </summary>
    public const string Module = "invoicing";

    private const string Resource = "alert";

    /// <summary>
    /// Lists the alerts newest first ("search" in title/message, exact "severity", grid protocol, "per_page" 5..100).
    /// </summary>
    /// <param name="search">The text to search.</param>
    /// <param name="severity">The severity filter.</param>
    /// <param name="perPage">The page size (default 15, clamped to 5..100).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet(Name = "alerts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AlertDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(
        [FromQuery] string? search,
        [FromQuery] string? severity,
        [FromQuery(Name = "per_page")] string? perPage,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ListAlertsQuery(GridRequestReader.Read(Request.Query), search, severity, perPage),
            cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var page = result.Page!;
        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page.Items, message, PageMeta(page)));
    }

    /// <summary>
    /// Lists the alerts in force: global ones plus those attached to the given target, most severe first.
    /// </summary>
    /// <param name="alertableType">The target alias.</param>
    /// <param name="alertableId">The target identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The alerts.</returns>
    [HttpGet("active", Name = "alerts.active")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AlertDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Active(
        [FromQuery(Name = "alertable_type")] string? alertableType,
        [FromQuery(Name = "alertable_id")] string? alertableId,
        CancellationToken cancellationToken)
    {
        var alerts = await mediator.Send(new ListActiveAlertsQuery(alertableType, alertableId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("alerts.messages.active", "Active alerts retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(alerts, message));
    }

    /// <summary>
    /// Gets an alert.
    /// </summary>
    /// <param name="id">The alert identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The alert.</returns>
    [HttpGet("{id:guid}", Name = "alerts.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<AlertDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var alert = await mediator.Send(new GetAlertQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(alert, message));
    }

    /// <summary>
    /// Creates an alert. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The alert fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created alert.</returns>
    [HttpPost(Name = "alerts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AlertDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateAlertCommand> validator, CancellationToken cancellationToken)
    {
        var payload = AlertPayload.Parse(body);
        var alert = await mediator.Send(payload.EnsureTypes(payload.ToCreateCommand(), validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("alerts.show", new { id = alert.Id, version = "1" }, ApiResponse.Success(alert, message));
    }

    /// <summary>
    /// Updates the supplied fields of an alert.
    /// </summary>
    /// <param name="id">The alert identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated alert.</returns>
    [HttpPut("{id:guid}", Name = "alerts.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AlertDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateAlertCommand> validator, CancellationToken cancellationToken)
    {
        var payload = AlertPayload.Parse(body);
        var alert = await mediator.Send(payload.EnsureTypes(payload.ToUpdateCommand(id), validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(alert, message));
    }

    /// <summary>
    /// Deletes an alert.
    /// </summary>
    /// <param name="id">The alert identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "alerts.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteAlertCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("deleted", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    private static Dictionary<string, object?> PageMeta(GridPagedResult<AlertDto> page) => new(StringComparer.Ordinal)
    {
        ["current_page"] = page.CurrentPage,
        ["last_page"] = page.LastPage,
        ["per_page"] = page.PerPage,
        ["total"] = page.Total,
    };
}
