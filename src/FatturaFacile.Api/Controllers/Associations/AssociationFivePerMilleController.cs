// <copyright file="AssociationFivePerMilleController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.FivePerMille;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The allocations of the 5x1000.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationFivePerMilleController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Lists the allocations (grid protocol).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("five-per-mille", Name = "associations.five-per-mille.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FivePerMilleAllocationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListFivePerMilleQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.five_per_mille_loaded", "Allocations retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Records an allocation received.</summary>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("five-per-mille", Name = "associations.five-per-mille.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FivePerMilleAllocationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store([FromBody] RecordFivePerMillePayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return StoreCoreAsync(payload, cancellationToken);
    }

    /// <summary>Exports the expenses of an allocation as CSV.</summary>
    /// <param name="id">The allocation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("five-per-mille/{id:guid}/csv", Name = "associations.five-per-mille.csv")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Csv(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetFivePerMilleCsvQuery(id), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    /// <summary>Records an expense paid with an allocation.</summary>
    /// <param name="id">The allocation.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The expense.</returns>
    [HttpPost("five-per-mille/{id:guid}/expenses", Name = "associations.five-per-mille.expenses.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FivePerMilleExpenseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Expense(Guid id, [FromBody] RecordFivePerMilleExpensePayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return ExpenseCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>How an allocation was used, by category.</summary>
    /// <param name="id">The allocation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpGet("five-per-mille/{id:guid}/report", Name = "associations.five-per-mille.report")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FivePerMilleReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Report(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetFivePerMilleReportQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.five_per_mille_loaded", "Allocations retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> ExpenseCoreAsync(Guid id, RecordFivePerMilleExpensePayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecordFivePerMilleExpenseCommand(id, payload.CategoryId, payload.IncurredOn, payload.Description, payload.Amount), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.five_per_mille_expense_recorded", "Expense recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> StoreCoreAsync(RecordFivePerMillePayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecordFivePerMilleCommand(payload.ReferenceYear, payload.ReceivedOn, payload.Amount, payload.PaymentMethod, payload.Notes), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.five_per_mille_recorded", "Allocation recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
