// <copyright file="ClmLinkedRecordsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Clm;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Clm.Links;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The records of other modules linked to a CLM contract, module "contracts" (Laravel "ClmLinkedRecordController"):
/// subscriptions, blanket orders, vendor bills and accruals.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/clm/contracts/{id:guid}/links")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ClmLinkedRecordsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = ClmClauseTemplatesController.Module;

    /// <summary>
    /// Links a record of another module to the contract, or reads it again when it is linked already; the consumed value of the
    /// contract follows. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The module and the record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the link.</returns>
    [HttpPost("", Name = "clm.links.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClmLinkedRecordDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] AttachClmLinkedRecordCommand body, CancellationToken cancellationToken)
    {
        var link = await mediator.Send(ClmCommandBinding.With(body, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.record_linked", "External record linked", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(link, message));
    }

    /// <summary>Removes a linked record from the contract (a soft delete); the consumed value of the contract follows.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="linkId">The link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer with a message.</returns>
    [HttpDelete("{linkId:guid}", Name = "clm.links.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, Guid linkId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DetachClmLinkedRecordCommand(id, linkId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.record_detached", "External record detached", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
