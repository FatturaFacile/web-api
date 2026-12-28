// <copyright file="MultiBranchArt36ActivitiesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.MultiBranch;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.MultiBranch;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Separate VAT activities of art. 36 DPR 633/72 (module "multi_branch").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/multi-branch")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MultiBranchArt36ActivitiesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "multi_branch";
    private const string CsrfCategory = "Security";
    private const string CsrfRule = "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)";
    private const string CsrfJustification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.";

    /// <summary>Lists the separate activities, the main one first; "is_active" filters them.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("art36/activities", Name = "multi-branch.art36.activities.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<VatActivityDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var list = new ListVatActivitiesQuery(GridRequestReader.Read(Request.Query), QueryFlags.Parse(new QueryReader(Request.Query).ReadText("is_active")));
        var result = await mediator.Send(list, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await MessageAsync("listed", "List loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a separate activity. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("art36/activities", Name = "multi-branch.art36.activities.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VatActivityDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveVatActivityCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MultiBranchPayload.ActivityAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("activity_saved", "Separate activity saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>A separate activity.</summary>
    /// <param name="id">The activity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("art36/activities/{id:guid}", Name = "multi-branch.art36.activities.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<VatActivityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetVatActivityQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a separate activity; a field that is not sent keeps its value.</summary>
    /// <param name="id">The activity.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("art36/activities/{id:guid}", Name = "multi-branch.art36.activities.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VatActivityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveVatActivityCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MultiBranchPayload.ActivityAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("activity_saved", "Separate activity saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a separate activity that is not in use.</summary>
    /// <param name="id">The activity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("art36/activities/{id:guid}", Name = "multi-branch.art36.activities.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteVatActivityCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("activity_deleted", "Separate activity deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("BRANCH.MSG." + key, fallback, cancellationToken);
}
