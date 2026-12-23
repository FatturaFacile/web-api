// <copyright file="PagoPaDictionaryController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The values the screens of PagoPA offer (Laravel "DictionaryController@pagopa").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal/pagopa/dictionary")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PagoPaDictionaryController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the aux digits, statuses, transports, providers, kinds of beneficiary and companies.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "pagopa.dictionary")]
    [ModuleAccess(EbillHubBillersController.Module)]
    [ProducesResponseType<ApiResponse<PagoPaDictionaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPagoPaDictionaryQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.dictionary_loaded", "PagoPA values retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
