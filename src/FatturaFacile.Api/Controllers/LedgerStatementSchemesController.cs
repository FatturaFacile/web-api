// <copyright file="LedgerStatementSchemesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.StatementSchemes;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The financial statement schemes of the tenant (Laravel "StatementSchemeController", module "ledger"): the layout of an income
/// statement or of a balance sheet.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/statement-schemes")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerStatementSchemesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the schemes by name, with their rows.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The schemes.</returns>
    [HttpGet(Name = "general-ledger.statement-schemes.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<StatementSchemeDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var schemes = await mediator.Send(new ListStatementSchemesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.statement_schemes_retrieved", "Statement schemes retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(schemes, message));
    }

    /// <summary>
    /// Creates a scheme with its rows. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The scheme fields and its rows.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created scheme.</returns>
    [HttpPost(Name = "general-ledger.statement-schemes.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StatementSchemeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateStatementSchemeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await StatementSchemePayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var scheme = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.statement_scheme_created", "Scheme created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(scheme, message));
    }

    /// <summary>
    /// Deletes a scheme and its rows.
    /// </summary>
    /// <param name="id">The scheme identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "general-ledger.statement-schemes.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteStatementSchemeCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.statement_scheme_deleted", "Scheme deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
