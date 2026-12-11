// <copyright file="ContractAuthoringNegotiationRoundsController.cs" company="Fattura Facile">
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
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// One negotiation round, module "contracts" (Laravel "NegotiationRoundController@close").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contract-authoring/negotiation-rounds")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContractAuthoringNegotiationRoundsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = ClmClauseTemplatesController.Module;

    /// <summary>
    /// Closes an open round with an outcome (agreed, countered, rejected or withdrawn); a round that is closed already answers
    /// 422. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The round.</param>
    /// <param name="body">The outcome and the closing summary.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closed round.</returns>
    [HttpPost("{id:guid}/close", Name = "contract-authoring.rounds.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractRoundDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, [FromBody] CloseContractRoundCommand body, CancellationToken cancellationToken)
    {
        var round = await mediator.Send(ContractAuthoringBinding.With(body, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.round_closed", "Negotiation round closed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(round, message));
    }
}
