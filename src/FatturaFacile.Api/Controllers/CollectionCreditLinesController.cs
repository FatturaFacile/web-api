// <copyright file="CollectionCreditLinesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CollectionRemittances;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.CollectionRemittances.CreditLines;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The bank credit lines (castelletto) and their utilisation, module "collection_remittances".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/collection-remittances/credit-lines")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CollectionCreditLinesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CollectionRemittancesController.Module;

    /// <summary>Gets the utilisation of the active lines per bank account. Query filter: bank_account_id.</summary>
    /// <param name="bankAccountId">The bank account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The banks.</returns>
    [HttpGet("dashboard", Name = "collections.credit-lines.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CreditLineBankDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Dashboard([FromQuery(Name = "bank_account_id")] string? bankAccountId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCreditLineDashboardQuery(bankAccountId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collection_remittances.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the credit lines. Query filters: bank_account_id, facility_type and active.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of lines, or the distinct values of a column.</returns>
    [HttpGet(Name = "collections.credit-lines.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CreditLineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = Request.Query;
        var request = new ListCreditLinesQuery(GridRequestReader.Read(query), query["bank_account_id"], query["facility_type"], query["active"]);
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("collection_remittances.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a credit line. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved credit line.</returns>
    [HttpPost(Name = "collections.credit-lines.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CreditLineDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCreditLineCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CollectionRemittancesPayload.CreditLineAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collection_remittances.messages.credit_line_saved", "The credit line was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a credit line. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The line.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved credit line.</returns>
    [HttpPut("{id:guid}", Name = "collections.credit-lines.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CreditLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCreditLineCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CollectionRemittancesPayload.CreditLineChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collection_remittances.messages.credit_line_saved", "The credit line was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
