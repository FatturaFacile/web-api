// <copyright file="ContractRegisterPartiesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ContractRegister;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.ContractRegister.Parties;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The parties of a contract of the register, module "contracts" (Laravel "ContractPartyController"): signatories, guarantors,
/// subcontractors and so on, besides the counterparty of the contract.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contract-register/{kind:" + ContractKinds.RoutePattern + "}/{id:guid}/parties")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContractRegisterPartiesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = ClmClauseTemplatesController.Module;

    /// <summary>Lists the parties of a contract, each resolved to a name from the contact, supplier or user it points at.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parties.</returns>
    [HttpGet("", Name = "contract-register.parties.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContractPartyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(string kind, Guid id, CancellationToken cancellationToken)
    {
        var parties = await mediator.Send(new ListContractPartiesQuery(kind, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.parties_retrieved", "Contract parties", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(parties, message));
    }

    /// <summary>
    /// Links a contact, supplier or user of the company to the contract with a role, or an external person by name. The same party
    /// can hold several roles, not the same one twice (409). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The party type, the party (or the name of an external person), the role, the e-mail and the notes.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the party.</returns>
    [HttpPost("", Name = "contract-register.parties.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractPartyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(string kind, Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateContractPartyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ContractRegisterPayload.CreatePartyAsync(kind, id, body, validator, cancellationToken).ConfigureAwait(false);
        var party = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.party_linked", "Party linked", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(party, message));
    }

    /// <summary>
    /// Removes the link between a party and the contract; the contact, supplier or user itself is untouched. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="partyId">The link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer with a message.</returns>
    [HttpDelete("{partyId:guid}", Name = "contract-register.parties.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(string kind, Guid id, Guid partyId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteContractPartyCommand(kind, id, partyId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.party_unlinked", "Party unlinked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
