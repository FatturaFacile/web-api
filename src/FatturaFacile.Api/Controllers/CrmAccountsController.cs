// <copyright file="CrmAccountsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Accounts;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Accounts, their health and their contact links.</summary>
/// <param name="mediator">The request sender.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CrmAccountsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "crm";

    /// <summary>Lists the accounts.</summary>
    /// <param name="tier">The tier.</param>
    /// <param name="[FromQuery(Name">The from query name.</param>
    /// <param name="[FromQuery(Name">The from query name.</param>
    /// <param name="search">The search.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("accounts")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListAccounts([FromQuery] string? tier = null, [FromQuery(Name = "churn_risk")] string? churnRisk = null, [FromQuery(Name = "contact_id")] Guid? contactId = null, [FromQuery] string? search = null, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmAccountsQuery(GridRequestReader.Read(Request.Query), tier, churnRisk, contactId, search), cancellationToken).ConfigureAwait(false);
        return await RespondAsync(result, "account", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the account to contact link decisions.</summary>
    /// <param name="outcome">The outcome.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("accounts/party-links")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> PartyLinks([FromQuery] string? outcome = null, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmPartyLinksQuery(GridRequestReader.Read(Request.Query, 50), outcome), cancellationToken).ConfigureAwait(false);
        return await RespondAsync(result, "account", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads an account.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("accounts/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowAccount(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCrmAccountQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", "account", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Evaluates the health of an account.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("accounts/{id:guid}/health")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Health(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new EvaluateCrmAccountHealthCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", "account", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates an account.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("accounts")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreAccount([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmAccountCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", "account", cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/accounts/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Updates an account.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("accounts/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateAccount(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmAccountCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", "account", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes an account.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("accounts/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyAccount(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmAccountCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private async Task<IActionResult> RespondAsync<T>(GridResult<T> result, string resource, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.ForResourceAsync("retrieved", resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
