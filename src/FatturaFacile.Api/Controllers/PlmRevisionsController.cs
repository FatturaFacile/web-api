// <copyright file="PlmRevisionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Plm;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Plm.Compliance;
using FatturaFacile.Application.Plm.Revisions;
using FatturaFacile.Application.Plm.Viewer;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The revisions of manufacturing items, module "plm".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/plm/revisions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PlmRevisionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "plm";

    /// <summary>Lists the revisions, the latest first.</summary>
    /// <param name="mfgItemId">The item.</param>
    /// <param name="status">The status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "plm.revisions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RevisionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "mfg_item_id")] string? mfgItemId, [FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRevisionsQuery(GridRequestReader.Read(Request.Query), mfgItemId, status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("plmApi.message.revisions", "Item revisions", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a draft revision.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "plm.revisions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RevisionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateRevisionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PlmPayload.RevisionAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.revision_saved", "Item revision saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads a revision.</summary>
    /// <param name="id">The revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "plm.revisions.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RevisionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRevisionQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.revision", "Item revision", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a draft revision.</summary>
    /// <param name="id">The revision.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "plm.revisions.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RevisionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRevisionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PlmPayload.RevisionChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.revision_saved", "Item revision saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a draft revision.</summary>
    /// <param name="id">The revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "plm.revisions.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRevisionCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Releases the first revision of an item.</summary>
    /// <param name="id">The revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/release", Name = "plm.revisions.release")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RevisionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Release(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReleaseRevisionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.revision_released", "Item revision released", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Retires a released revision.</summary>
    /// <param name="id">The revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/obsolete", Name = "plm.revisions.obsolete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RevisionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Obsolete(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ObsoleteRevisionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.revision_obsoleted", "Item revision made obsolete", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Evaluates the dossier and the environmental compliance.</summary>
    /// <param name="id">The revision.</param>
    /// <param name="strategy">The strategy code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/compliance", Name = "plm.revisions.compliance.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ComplianceEvaluationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Compliance(Guid id, [FromQuery(Name = "strategy")] string? strategy, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRevisionComplianceQuery(id, strategy), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.compliance", "Compliance evaluation", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records the dossier and the compliance flags.</summary>
    /// <param name="id">The revision.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/compliance", Name = "plm.revisions.compliance.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ComplianceEvaluationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateCompliance(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRevisionComplianceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PlmPayload.ComplianceAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.compliance_saved", "Compliance dossier saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads what the drawing viewer shows.</summary>
    /// <param name="id">The revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/viewer-manifest", Name = "plm.revisions.viewer_manifest")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ViewerManifestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ViewerManifest(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetViewerManifestQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.viewer_manifest", "Viewer manifest", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
