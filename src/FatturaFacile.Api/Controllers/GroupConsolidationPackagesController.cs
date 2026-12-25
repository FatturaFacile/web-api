// <copyright file="GroupConsolidationPackagesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.GroupConsolidation;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.GroupConsolidation;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Reporting packages and account mappings.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GroupConsolidationRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GroupConsolidationPackagesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The package of an entity; data is null when there is none.</summary>
    /// <param name="nodeId">The node.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("nodes/{nodeId:guid}/package", Name = "group-consolidation.packages.show")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<PackageDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid nodeId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPackageQuery(nodeId), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes the package of an entity.</summary>
    /// <param name="nodeId">The node.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("nodes/{nodeId:guid}/package", Name = "group-consolidation.packages.destroy")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid nodeId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePackageCommand(nodeId), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("PACKAGE_DELETED", "The reporting package was deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Builds the package from the books of the company of the entity.</summary>
    /// <param name="nodeId">The node.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("nodes/{nodeId:guid}/package/extract", Name = "group-consolidation.packages.extract")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PackageDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> Extract(Guid nodeId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExtractPackageCommand(nodeId), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("PACKAGE_SAVED", "The reporting package was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Builds the package from a CSV, XLSX or JSON file.</summary>
    /// <param name="nodeId">The node.</param>
    /// <param name="file">The file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("nodes/{nodeId:guid}/package/import", Name = "group-consolidation.packages.import")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ImportPackageCommandValidator.MaxBytes + (64 * 1024))]
    [ProducesResponseType<ApiResponse<PackageDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    [SuppressMessage("Security", "S5693:Limit the content length of HTTP requests", Justification = "Package files of up to 20 MiB are accepted; the request stays limited just above that.")]
    public async Task<IActionResult> Import(Guid nodeId, IFormFile? file, CancellationToken cancellationToken)
    {
        var content = await GroupConsolidationPayload.FileAsync(file, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new ImportPackageCommand(nodeId, file?.FileName, content), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("PACKAGE_SAVED", "The reporting package was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>The account mappings of a perimeter.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}/account-mappings", Name = "group-consolidation.mappings.index")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AccountMappingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Mappings(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListAccountMappingsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Replaces the account mappings.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("perimeters/{id:guid}/account-mappings", Name = "group-consolidation.mappings.replace")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AccountMappingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> ReplaceMappings(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveAccountMappingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GroupConsolidationPayload.MappingsAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("MAPPINGS_SAVED", "The account mappings were saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("CONS.MSG." + key, fallback, cancellationToken);
}
