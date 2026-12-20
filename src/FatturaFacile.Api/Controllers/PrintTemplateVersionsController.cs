// <copyright file="PrintTemplateVersionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PrintDesigner;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The version history of a print template, module "print_designer": the list, one version with its snapshot and the rollback that restores a version
/// as a new one. Send an "Idempotency-Key" header to make the retries of a write safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/print-templates/{id:guid}/versions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PrintTemplateVersionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the versions of a template, the latest first, with the elements added, removed and changed since the previous one.</summary>
    /// <param name="id">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The versions.</returns>
    [HttpGet(Name = "print-templates.versions.index")]
    [ModuleAccess(PrintTemplatesController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PrintTemplateVersionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPrintTemplateVersionsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("printDesigner.message.listed", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets a version of a template with the layout, the stylesheet, the protected zones and the sheet it stored.</summary>
    /// <param name="id">The template.</param>
    /// <param name="versionNumber">The number of the version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The version.</returns>
    [HttpGet("{versionNumber:int}", Name = "print-templates.versions.show")]
    [ModuleAccess(PrintTemplatesController.Module)]
    [ProducesResponseType<ApiResponse<PrintTemplateVersionDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, int versionNumber, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPrintTemplateVersionQuery(id, versionNumber), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("printDesigner.message.shown", "Template loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Restores a version as a new version of a template of the company; a system template is read-only.</summary>
    /// <param name="id">The template.</param>
    /// <param name="versionNumber">The number of the version to restore.</param>
    /// <param name="body">The request body, which may be empty: "change_summary".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template at its new version.</returns>
    [HttpPost("{versionNumber:int}/rollback", Name = "print-templates.versions.rollback")]
    [ModuleAccess(PrintTemplatesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrintTemplateDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Rollback(Guid id, int versionNumber, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RollbackPrintTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PrintDesignerPayload.RollbackAsync(id, versionNumber, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("printDesigner.message.rolledBack", "Version restored as a new version.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
