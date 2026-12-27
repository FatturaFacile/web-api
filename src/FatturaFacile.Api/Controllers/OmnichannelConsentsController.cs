// <copyright file="OmnichannelConsentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.OmnichannelMessaging;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.OmnichannelMessaging;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The consent register.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(OmnichannelRoutes.Root + "/consents")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class OmnichannelConsentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{

    /// <summary>Lists the consents.</summary>
    /// <param name="phone">Only of this number.</param>
    /// <param name="contactId">Only of this contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of consents.</returns>
    [HttpGet(Name = "omnichannel.consents.index")]
    [ModuleAccess(OmnichannelRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OmniConsentDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromQuery(Name = "phone_e164")] string? phone, [FromQuery(Name = "contact_id")] Guid? contactId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListOmniConsentsQuery(GridRequestReader.Read(Request.Query), phone, contactId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("omnichannel.messages.consents_listed", "Consents loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Records an opt-in.</summary>
    /// <param name="input">The consent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored or new consent.</returns>
    [HttpPost(Name = "omnichannel.consents.store")]
    [ModuleAccess(OmnichannelRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OmniConsentDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Record([FromBody] OmniConsentInput input, CancellationToken cancellationToken)
    {
        var consent = await mediator.Send(new RecordOmniConsentCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.consent_recorded", "Consent recorded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(consent, message));
    }

    /// <summary>Opts a recipient out.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The consent.</returns>
    [HttpPost("{id:guid}/opt-out", Name = "omnichannel.consents.opt-out")]
    [ModuleAccess(OmnichannelRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OmniConsentDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> OptOut(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] OmniOptOutBody? body, CancellationToken cancellationToken)
    {
        var consent = await mediator.Send(new OptOutOmniConsentCommand(id, body?.Reason), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.consent_opted_out", "Recipient opted out.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(consent, message));
    }
}
