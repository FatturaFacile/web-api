// <copyright file="CommunicationContactsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Communication;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The channel preferences of contacts.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CommunicationRoutes.Root + "/contacts/{id:guid}/preferences")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CommunicationContactsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Shows every channel with its opt-out and marketing consent.</summary>
    /// <param name="id">The contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The channels.</returns>
    [HttpGet(Name = "communication.contacts.preferences.show")]
    [ModuleAccess(CommunicationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContactPreferenceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(new GetContactPreferencesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.preferences_loaded", "Preferences loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows, message));
    }

    /// <summary>Opts the contact out of, or back into, a channel.</summary>
    /// <param name="id">The contact.</param>
    /// <param name="input">The preference.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The channels.</returns>
    [HttpPut(Name = "communication.contacts.preferences.update")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContactPreferenceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] ContactPreferenceInput input, CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(new SaveContactPreferenceCommand(id, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.preference_saved", "Preference saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows, message));
    }
}
