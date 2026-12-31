// <copyright file="AssociationContactsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.AreaLinks;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The personal links of contacts to the member area.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/contacts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationContactsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Sends a contact the personal link to the member area.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>202 when sent.</returns>
    [HttpPost("{id:guid}/area-link", Name = "associations.contacts.area-link.send")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SendAreaLink(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new SendContactAreaLinkCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.area_link_sent", "Link sent", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Revokes the personal links of a contact to the member area.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204 when revoked.</returns>
    [HttpDelete("{id:guid}/area-link", Name = "associations.contacts.area-link.revoke")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RevokeAreaLink(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new RevokeContactAreaLinkCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
