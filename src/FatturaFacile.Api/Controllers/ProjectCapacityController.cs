// <copyright file="ProjectCapacityController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProjectManagement.Resources;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Weekly load of people against their capacity, module "projects".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/projects/resource-capacity")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProjectCapacityController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "projects";

    /// <summary>Reads the planned load per person and week against the capacity; over-allocated weeks are flagged.</summary>
    /// <param name="from">The first day of the window (yyyy-MM-dd).</param>
    /// <param name="to">The last day of the window, at most 26 weeks after the first.</param>
    /// <param name="userId">Only this person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "projects.resource-capacity")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PersonCapacityDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery] string? from, [FromQuery] string? to, [FromQuery(Name = "user_id")] string? userId, CancellationToken cancellationToken)
    {
        // An identifier that is not a UUID matches nothing.
        Guid? person = null;
        if (!string.IsNullOrEmpty(userId))
        {
            person = Guid.TryParse(userId, out var parsed) ? parsed : Guid.Empty;
        }

        var result = await mediator.Send(new GetResourceCapacityQuery(from, to, person), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.resource_capacity", "Resource capacity", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
