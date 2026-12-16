// <copyright file="AnalyticalCentersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AnalyticalAccounting;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AnalyticalAccounting.Centers;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The cost and profit center tree of the management accounting (Mod 018): list, tree, flat list, ancestors, descendants and CRUD, module "analytical_accounting".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/analytical/centers")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AnalyticalCentersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module the analytical accounting endpoints belong to.</summary>
    public const string Module = "analytical_accounting";

    /// <summary>Lists the centers by code, a page at a time; filters "center_type", "category" and "is_active".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of centers.</returns>
    [HttpGet(Name = "analytical.centers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CenterDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCentersQuery(GridRequestReader.Read(Request.Query), AnalyticalPayload.Filter(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("analyticalApi.message.centers", "Centers", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Gets the nested tree of centers; "root_id" limits it to a subtree and "active_only" hides the inactive centers.</summary>
    /// <param name="rootId">The root of the subtree.</param>
    /// <param name="activeOnly">The flag that keeps the active centers only.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tree.</returns>
    [HttpGet("tree", Name = "analytical.centers.tree")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CenterTreeNodeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Tree([FromQuery(Name = "root_id")] string? rootId, [FromQuery(Name = "active_only")] string? activeOnly, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCenterTreeQuery(string.IsNullOrWhiteSpace(rootId) ? null : rootId, AnalyticalJson.IsOn(activeOnly)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.center_tree", "Center tree", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the centers depth first, each with its depth and path; "active_only" hides the inactive centers.</summary>
    /// <param name="activeOnly">The flag that keeps the active centers only.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The centers.</returns>
    [HttpGet("flat", Name = "analytical.centers.flat")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CenterRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Flat([FromQuery(Name = "active_only")] string? activeOnly, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListFlatCentersQuery(AnalyticalJson.IsOn(activeOnly)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.centers_flat", "Centers in tree order", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets one center.</summary>
    /// <param name="id">The center.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The center as it is stored.</returns>
    [HttpGet("{id:guid}", Name = "analytical.centers.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CenterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCenterQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.center", "Center", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets the ancestors of a center, by code.</summary>
    /// <param name="id">The center.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ancestors.</returns>
    [HttpGet("{id:guid}/ancestors", Name = "analytical.centers.ancestors")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CenterRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Ancestors(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRelatedCentersQuery(id, Descendants: false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.center_ancestors", "Ancestors of the center", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets the descendants of a center, by code.</summary>
    /// <param name="id">The center.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The descendants.</returns>
    [HttpGet("{id:guid}/descendants", Name = "analytical.centers.descendants")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CenterRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Descendants(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRelatedCentersQuery(id, Descendants: true), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.center_descendants", "Descendants of the center", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a center. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new center.</returns>
    [HttpPost(Name = "analytical.centers.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CenterDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCenterCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AnalyticalPayload.CenterAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.center_saved", "Center saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes the fields of a center that were sent; a move re-validates the tree.</summary>
    /// <param name="id">The center.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved center.</returns>
    [HttpPut("{id:guid}", Name = "analytical.centers.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CenterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCenterCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AnalyticalPayload.CenterChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.center_saved", "Center saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deactivates a center and, with "with_descendants", its whole subtree. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The center.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The center as it is stored.</returns>
    [HttpPost("{id:guid}/deactivate", Name = "analytical.centers.deactivate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CenterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var withDescendants = await AnalyticalPayload.FlagAsync(Request, "with_descendants", cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new DeactivateCenterCommand(id, withDescendants), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.center_deactivated", "Center deactivated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a center (soft delete) that has no children and that nothing references.</summary>
    /// <param name="id">The center.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("{id:guid}", Name = "analytical.centers.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCenterCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
