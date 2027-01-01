// <copyright file="ReturnableItemsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.ReturnableItems;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Dashboard, container types and demurrage rules of the returnable transport items, module "rti".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/rti")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReturnableItemsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module of the endpoints.</summary>
    public const string Module = "rti";

    /// <summary>The figures of the module.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("dashboard", Name = "rti.dashboard")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetRtiDashboardQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>The container types.</summary>
    /// <param name="category">Container category filter.</param>
    /// <param name="trackingMode">Serialized or pool tracking filter.</param>
    /// <param name="isActive">Active or inactive filter.</param>
    /// <param name="search">Text searched in the codes and names.</param>
    /// <param name="page">Page number, from 1.</param>
    /// <param name="perPage">Rows per page, 25 by default and at most 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("container-types", Name = "rti.container-types.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Types(
        [FromQuery] string? category,
        [FromQuery(Name = "tracking_mode")] string? trackingMode,
        [FromQuery(Name = "is_active")] bool? isActive,
        [FromQuery] string? search,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListRtiContainerTypesQuery(category, trackingMode, isActive, search, page ?? 1, perPage ?? 25), cancellationToken).ConfigureAwait(false)));

    /// <summary>One container type.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("container-types/{id:guid}", Name = "rti.container-types.show")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Type(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetRtiContainerTypeQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Creates a container type.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the response envelope.</returns>
    [HttpPost("container-types", Name = "rti.container-types.store")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> StoreType([FromBody] RtiContainerTypeInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new SaveRtiContainerTypeCommand(Id: null, input), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(data, await MessageAsync("type_saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes a container type.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpPut("container-types/{id:guid}", Name = "rti.container-types.update")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> UpdateType(Guid id, [FromBody] RtiContainerTypeInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new SaveRtiContainerTypeCommand(id, input), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("type_saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Deletes an unused container type.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpDelete("container-types/{id:guid}", Name = "rti.container-types.destroy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> DestroyType(Guid id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new DeleteRtiContainerTypeCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("type_deleted", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The demurrage rules.</summary>
    /// <param name="typeId">Container type filter.</param>
    /// <param name="counterpartyType">Counterparty kind: customer, supplier or carrier.</param>
    /// <param name="counterpartyId">Counterparty contact identifier.</param>
    /// <param name="isActive">Active or inactive filter.</param>
    /// <param name="page">Page number, from 1.</param>
    /// <param name="perPage">Rows per page, 25 by default and at most 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("rules", Name = "rti.rules.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Rules(
        [FromQuery(Name = "rti_container_type_id")] Guid? typeId,
        [FromQuery(Name = "counterparty_type")] string? counterpartyType,
        [FromQuery(Name = "counterparty_id")] Guid? counterpartyId,
        [FromQuery(Name = "is_active")] bool? isActive,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListRtiRulesQuery(typeId, counterpartyType, counterpartyId, isActive, page ?? 1, perPage ?? 25), cancellationToken).ConfigureAwait(false)));

    /// <summary>The terms that would apply.</summary>
    /// <param name="typeId">Container type filter.</param>
    /// <param name="counterpartyType">Counterparty kind: customer, supplier or carrier.</param>
    /// <param name="counterpartyId">Counterparty contact identifier.</param>
    /// <param name="on">Day the terms are resolved for; today by default.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("rules/resolve", Name = "rti.rules.resolve")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Resolve(
        [FromQuery(Name = "rti_container_type_id")] Guid typeId,
        [FromQuery(Name = "counterparty_type")] string? counterpartyType,
        [FromQuery(Name = "counterparty_id")] Guid? counterpartyId,
        [FromQuery] DateOnly? on,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ResolveRtiTermsQuery(typeId, counterpartyType ?? "customer", counterpartyId, on), cancellationToken).ConfigureAwait(false)));

    /// <summary>One rule.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("rules/{id:guid}", Name = "rti.rules.show")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Rule(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetRtiRuleQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Creates a rule.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the response envelope.</returns>
    [HttpPost("rules", Name = "rti.rules.store")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> StoreRule([FromBody] RtiRuleInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new SaveRtiRuleCommand(Id: null, input), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(data, await MessageAsync("rule_saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes a rule.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpPut("rules/{id:guid}", Name = "rti.rules.update")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> UpdateRule(Guid id, [FromBody] RtiRuleInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new SaveRtiRuleCommand(id, input), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("rule_saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Deletes a rule.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpDelete("rules/{id:guid}", Name = "rti.rules.destroy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> DestroyRule(Guid id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new DeleteRtiRuleCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("rule_deleted", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> MessageAsync(string key, CancellationToken cancellationToken) =>
        messages.TranslateAsync("RTI.MSG." + key, "Operation successful", cancellationToken);
}
