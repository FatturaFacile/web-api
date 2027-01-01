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
using Microsoft.AspNetCore.Http;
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
    /// <returns>The result.</returns>
    [HttpGet("dashboard", Name = "rti.dashboard")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetRtiDashboardQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>The container types.</summary>
    /// <param name="category">The category.</param>
    /// <param name="trackingMode">The tracking mode.</param>
    /// <param name="isActive">The is active.</param>
    /// <param name="search">The search.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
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
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("container-types/{id:guid}", Name = "rti.container-types.show")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Type(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetRtiContainerTypeQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Creates a container type.</summary>
    /// <param name="input">The input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("container-types", Name = "rti.container-types.store")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> StoreType([FromBody] RtiContainerTypeInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new SaveRtiContainerTypeCommand(null, input), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(data, await MessageAsync("type_saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes a container type.</summary>
    /// <param name="id">The id.</param>
    /// <param name="input">The input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("container-types/{id:guid}", Name = "rti.container-types.update")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> UpdateType(Guid id, [FromBody] RtiContainerTypeInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new SaveRtiContainerTypeCommand(id, input), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("type_saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Deletes an unused container type.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("container-types/{id:guid}", Name = "rti.container-types.destroy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> DestroyType(Guid id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new DeleteRtiContainerTypeCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("type_deleted", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The demurrage rules.</summary>
    /// <param name="typeId">The type id.</param>
    /// <param name="counterpartyType">The counterparty type.</param>
    /// <param name="counterpartyId">The counterparty id.</param>
    /// <param name="isActive">The is active.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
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
    /// <param name="typeId">The type id.</param>
    /// <param name="counterpartyType">The counterparty type.</param>
    /// <param name="counterpartyId">The counterparty id.</param>
    /// <param name="on">The on.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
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
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("rules/{id:guid}", Name = "rti.rules.show")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Rule(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetRtiRuleQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Creates a rule.</summary>
    /// <param name="input">The input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("rules", Name = "rti.rules.store")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> StoreRule([FromBody] RtiRuleInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new SaveRtiRuleCommand(null, input), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(data, await MessageAsync("rule_saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes a rule.</summary>
    /// <param name="id">The id.</param>
    /// <param name="input">The input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("rules/{id:guid}", Name = "rti.rules.update")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> UpdateRule(Guid id, [FromBody] RtiRuleInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new SaveRtiRuleCommand(id, input), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("rule_saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Deletes a rule.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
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
