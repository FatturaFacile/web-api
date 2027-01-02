// <copyright file="AssociationRegistryImportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Associations.RegistryImports;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The import of the registry from a CSV file, in two steps.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/registry-imports")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationRegistryImportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Analyses a CSV file without changing the registry.</summary>
    /// <param name="file">The CSV file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview.</returns>
    [HttpPost("", Name = "associations.registry-imports.preview")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    [ProducesResponseType<ApiResponse<RegistryImportDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(IFormFile? file, CancellationToken cancellationToken)
    {
        ReadOnlyMemory<byte>? content = null;
        if (file is not null)
        {
            var buffer = new MemoryStream();
            await using (buffer.ConfigureAwait(false))
            {
                await file.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
                content = buffer.ToArray();
            }
        }

        var result = await mediator.Send(new PreviewRegistryImportCommand(file?.FileName, content), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.registry_import_analysed", "File analysed", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Shows the preview of an import.</summary>
    /// <param name="id">The import.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the preview of the import.</returns>
    [HttpGet("{id:guid}", Name = "associations.registry-imports.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RegistryImportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRegistryImportQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.registry_import_loaded", "Import retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Applies an analysed import to the registry.</summary>
    /// <param name="id">The import.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was done.</returns>
    [HttpPost("{id:guid}/commit", Name = "associations.registry-imports.commit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RegistryImportResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Commit(Guid id, [FromBody] CommitRegistryImportPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return CommitCoreAsync(id, payload, cancellationToken);
    }

    private async Task<IActionResult> CommitCoreAsync(Guid id, CommitRegistryImportPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CommitRegistryImportCommand(id, payload.OnDuplicate), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.registry_import_committed", "Import applied", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
