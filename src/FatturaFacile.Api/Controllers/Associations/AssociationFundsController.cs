// <copyright file="AssociationFundsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.Funds;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The restricted funds of the association.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/nonprofit")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationFundsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Lists the funds (grid protocol).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("funds", Name = "associations.nonprofit.funds.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FundDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListFundsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.funds_loaded", "Funds retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Opens a restricted fund.</summary>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("funds", Name = "associations.nonprofit.funds.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FundDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> Store([FromBody] CreateAssociationFundPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return StoreCoreAsync(payload, cancellationToken);
    }

    /// <summary>Changes a fund.</summary>
    /// <param name="id">The fund.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("funds/{id:guid}", Name = "associations.nonprofit.funds.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FundDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> Update(Guid id, [FromBody] UpdateAssociationFundPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return UpdateCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Income, releases and balance of every fund.</summary>
    /// <param name="year">The year to close at.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("fund-balances", Name = "associations.nonprofit.funds.balances")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FundBalancesDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Balances([FromQuery] int? year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetFundBalancesQuery(year), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.fund_balances_loaded", "Fund balances retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the movements of a fund (grid protocol).</summary>
    /// <param name="id">The fund.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("funds/{id:guid}/movements", Name = "associations.nonprofit.funds.movements.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FundMovementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Movements(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListFundMovementsQuery(id, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.fund_movements_loaded", "Fund movements retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Allocates to or releases from a fund.</summary>
    /// <param name="id">The fund.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("funds/{id:guid}/movements", Name = "associations.nonprofit.funds.movements.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FundMovementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> RecordMovement(Guid id, [FromBody] RecordAssociationFundMovementPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return RecordMovementCoreAsync(id, payload, cancellationToken);
    }

    private async Task<IActionResult> StoreCoreAsync(CreateAssociationFundPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateFundCommand(payload.Code, payload.Name, payload.FundType, payload.Description, payload.TargetAmount, payload.StartsOn, payload.EndsOn, payload.IsActive), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.fund_created", "Fund created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> UpdateCoreAsync(Guid id, UpdateAssociationFundPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateFundCommand(id, payload.CodeChange, payload.NameChange, payload.FundTypeChange, payload.DescriptionChange, payload.TargetAmountChange, payload.StartsOnChange, payload.EndsOnChange, payload.IsActive), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.fund_updated", "Fund updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> RecordMovementCoreAsync(Guid id, RecordAssociationFundMovementPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecordFundMovementCommand(id, payload.Direction, payload.Amount, payload.MovedOn, payload.Description), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.fund_movement_recorded", "Fund movement recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
