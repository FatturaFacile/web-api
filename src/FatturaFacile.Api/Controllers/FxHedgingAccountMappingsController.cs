// <copyright file="FxHedgingAccountMappingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.FxHedging;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FxHedging.AccountMappings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The ledger accounts the posting roles of the treasury are mapped to, module "treasury".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fx-hedging/account-mappings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class FxHedgingAccountMappingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = FxHedgingController.Module;

    /// <summary>Lists every posting role with the OIC 32 / Swiss GAAP FER 27 template of the jurisdiction and the account the company mapped.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One row per role.</returns>
    [HttpGet(Name = "fx-hedging.account-mappings.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AccountMappingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListAccountMappingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Maps posting roles to ledger accounts; a role already mapped is replaced. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overview after the change.</returns>
    [HttpPut(Name = "fx-hedging.account-mappings.save")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AccountMappingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Save([FromBody] JsonElement body, [FromServices] IValidator<SaveAccountMappingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FxHedgingPayload.MappingsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.mappings_saved", "The account mapping was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
