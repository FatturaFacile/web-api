// <copyright file="EbillHubDictionaryController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PagoPaEbillHub;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The values the screens of the eBill hub offer (Laravel "DictionaryController@ebill").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal/ebill/dictionary")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class EbillHubDictionaryController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the networks, fallback channels, statuses, providers and companies.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "ebill-hub.dictionary")]
    [ModuleAccess(EbillHubBillersController.Module)]
    [ProducesResponseType<ApiResponse<EbillHubDictionaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEbillHubDictionaryQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ebill_hub.message.loaded", "eBill hub values retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
