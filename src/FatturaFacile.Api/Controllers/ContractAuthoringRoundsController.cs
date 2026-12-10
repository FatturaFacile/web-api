// <copyright file="ContractAuthoringRoundsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ContractAuthoring;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractAuthoring.Rounds;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The negotiation rounds of a contract, module "contracts" (Laravel "NegotiationRoundController"): one open round at a time.
/// The contract kind is "customer" (a service contract) or "supplier" (a framework agreement of procurement).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contract-authoring/contracts/{kind:" + ContractKinds.RoutePattern + "}/{id:guid}/rounds")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContractAuthoringRoundsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = ClmClauseTemplatesController.Module;

    /// <summary>Lists the negotiation rounds of a contract, the latest first.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rounds.</returns>
    [HttpGet("", Name = "contract-authoring.rounds.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContractRoundDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(string kind, Guid id, CancellationToken cancellationToken)
    {
        var rounds = await mediator.Send(new ListContractRoundsQuery(kind, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.rounds_retrieved", "Negotiation rounds", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rounds, message));
    }

    /// <summary>
    /// Opens the next negotiation round; a contract with an open round answers 422. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The opening summary.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the round.</returns>
    [HttpPost("", Name = "contract-authoring.rounds.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractRoundDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(string kind, Guid id, [FromBody] OpenContractRoundCommand body, CancellationToken cancellationToken)
    {
        var round = await mediator.Send(ContractAuthoringBinding.With(body, kind, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.round_opened", "Negotiation round opened", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(round, message));
    }
}
