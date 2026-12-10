// <copyright file="ClmClauseTemplatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Clm;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Clm.ClauseTemplates;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The clause library of the contract lifecycle management, module "contracts" (Laravel "ClmClauseTemplateController"): the
/// templates of the company and the global ones, which can be read but not changed.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/clm/clause-templates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ClmClauseTemplatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = "contracts";

    private const int DefaultPerPage = 100;

    /// <summary>
    /// Lists the clause templates, in library order. The legacy filters "category", "governing_law", "is_onerous_art_1341",
    /// "search" and "active_only" (true unless sent) narrow the list.
    /// </summary>
    /// <param name="category">The category to keep.</param>
    /// <param name="governingLaw">The governing law to keep.</param>
    /// <param name="isOnerousArt1341">Whether to keep the onerous (true) or the ordinary (false) clauses.</param>
    /// <param name="search">The text to look for in the code and the title.</param>
    /// <param name="activeOnly">Whether to leave out inactive templates.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of templates, or the distinct values of a column.</returns>
    [HttpGet("", Name = "clm.clause-templates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ClmClauseTemplateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "category")] string? category,
        [FromQuery(Name = "governing_law")] string? governingLaw,
        [FromQuery(Name = "is_onerous_art_1341")] string? isOnerousArt1341,
        [FromQuery(Name = "search")] string? search,
        [FromQuery(Name = "active_only")] string? activeOnly,
        CancellationToken cancellationToken)
    {
        var filter = new ClmClauseTemplateFilter(category, governingLaw, ClmQuery.Flag(isOnerousArt1341), search, ClmQuery.Flag(activeOnly) ?? true);
        var result = await mediator.Send(new ListClmClauseTemplatesQuery(GridRequestReader.Read(Request.Query, DefaultPerPage), filter), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("clm.messages.clause_templates_retrieved", "Clause templates", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a clause template of the company. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the template.</returns>
    [HttpPost("", Name = "clm.clause-templates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClmClauseTemplateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateClmClauseTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ClmPayload.CreateTemplateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var template = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.clause_template_created", "Clause template created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(template, message));
    }

    /// <summary>
    /// Changes a clause template of the company: only the fields that are sent change, and the revision number grows. A
    /// global template cannot be changed. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The template.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved template.</returns>
    [HttpPut("{id:guid}", Name = "clm.clause-templates.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClmClauseTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateClmClauseTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ClmPayload.UpdateTemplateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var template = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.clause_template_updated", "Clause template updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(template, message));
    }

    /// <summary>Deletes a clause template of the company (a soft delete); a global template cannot be deleted.</summary>
    /// <param name="id">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer with a message.</returns>
    [HttpDelete("{id:guid}", Name = "clm.clause-templates.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteClmClauseTemplateCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.clause_template_deleted", "Clause template deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
