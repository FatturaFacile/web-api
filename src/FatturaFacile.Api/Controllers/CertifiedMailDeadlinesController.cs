// <copyright file="CertifiedMailDeadlinesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CertifiedMail;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.CertifiedMail;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Peremptory deadlines of the certified acts and the figures of the command center.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/certified-mail")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CertifiedMailDeadlinesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "certified_mail";

    /// <summary>Figures of the command center.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("dashboard-stats", Name = "certified-mail.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]

    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetDashboardQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Lists the deadlines by due date.</summary>
    /// <param name="filter">The filters and the page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("deadlines", Name = "certified-mail.deadlines.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DeadlineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> Deadlines([FromQuery] CertifiedDeadlineFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return DeadlinesAsync(filter, cancellationToken);
    }

    /// <summary>Marks a deadline as resolved.</summary>
    /// <param name="id">The deadline.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("deadlines/{id:guid}/resolve", Name = "certified-mail.deadlines.resolve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DeadlineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Resolve(
        Guid id,
        [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<ResolveDeadlineCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await CertifiedMailPayload.ResolveAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("certifiedMail.server.deadlineResolved", "The deadline was marked as resolved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> DeadlinesAsync(CertifiedDeadlineFilter filter, CancellationToken cancellationToken)
    {
        var query = new ListDeadlinesQuery(
            filter.UrgencyLevel,
            filter.Status,
            filter.MessageId,
            filter.DueFrom,
            filter.DueTo,
            CertifiedMailPaging.Page(filter.Page),
            CertifiedMailPaging.PerPage(filter.PerPage));
        return Ok(ApiResponse.Paged(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }
}
