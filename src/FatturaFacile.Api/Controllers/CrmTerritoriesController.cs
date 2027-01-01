// <copyright file="CrmTerritoriesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Forecasting;
using FatturaFacile.Application.Crm.Territories;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Sales territories and quotas.</summary>
/// <param name="mediator">The request sender.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CrmTerritoriesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "crm";
    private const string Territory = "territory";
    private const string Quota = "sales_quota";

    /// <summary>Lists the territories.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The territories.</returns>
    [HttpGet("territories")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListTerritories(CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new ListCrmTerritoriesQuery(), cancellationToken).ConfigureAwait(false), "retrieved", Territory, cancellationToken).ConfigureAwait(false);

    /// <summary>Reads a territory.</summary>
    /// <param name="id">The territory.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the territory.</returns>
    [HttpGet("territories/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowTerritory(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmTerritoriesQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result[0], "retrieved", Territory, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a territory.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The territory.</returns>
    [HttpPost("territories")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreTerritory([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmTerritoryCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Territory, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/territories/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Changes a territory.</summary>
    /// <param name="id">The territory.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the territory.</returns>
    [HttpPut("territories/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateTerritory(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmTerritoryCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Territory, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a territory.</summary>
    /// <param name="id">The territory.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("territories/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyTerritory(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmTerritoryCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Places every account in the first territory it matches.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("territories/assign")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Assign(CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new AssignCrmTerritoriesCommand(), cancellationToken).ConfigureAwait(false), "updated", Territory, cancellationToken).ConfigureAwait(false);

    /// <summary>Lists the accounts of a territory.</summary>
    /// <param name="id">The territory.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts.</returns>
    [HttpGet("territories/{id:guid}/accounts")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> TerritoryAccounts(Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new ListCrmTerritoryAccountsQuery(id), cancellationToken).ConfigureAwait(false), "retrieved", Territory, cancellationToken).ConfigureAwait(false);

    /// <summary>Places an account in a territory by hand, or takes it out.</summary>
    /// <param name="id">The account.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The membership.</returns>
    [HttpPost("accounts/{id:guid}/territory")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SetAccountTerritory(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SetCrmAccountTerritoryCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Territory, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the quotas with their attainment.</summary>
    /// <param name="assigneeId">The representative, as the screen sends it.</param>
    /// <param name="userId">The representative.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quotas.</returns>
    [HttpGet("sales-quotas")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListQuotas([FromQuery(Name = "assignee_id")] Guid? assigneeId, [FromQuery(Name = "user_id")] Guid? userId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmQuotasQuery(UserId: assigneeId ?? userId), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "retrieved", Quota, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads a quota.</summary>
    /// <param name="id">The quota.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the quota.</returns>
    [HttpGet("sales-quotas/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowQuota(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmQuotasQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result[0], "retrieved", Quota, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a quota.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quota.</returns>
    [HttpPost("sales-quotas")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreQuota([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmQuotaCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Quota, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/sales-quotas/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Changes a quota.</summary>
    /// <param name="id">The quota.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the quota.</returns>
    [HttpPut("sales-quotas/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateQuota(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmQuotaCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Quota, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a quota.</summary>
    /// <param name="id">The quota.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("sales-quotas/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyQuota(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmQuotaCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private async Task<IActionResult> AnswerAsync<T>(T result, string verb, string resource, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(result, await messages.ForResourceAsync(verb, resource, cancellationToken).ConfigureAwait(false)));
}
