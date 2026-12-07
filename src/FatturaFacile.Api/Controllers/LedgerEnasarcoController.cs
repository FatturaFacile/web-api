// <copyright file="LedgerEnasarcoController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Enasarco;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The ENASARCO contribution of the principal (Laravel "EnasarcoController", module "ledger"): the parameters of each year and agent
/// type, the quarterly statements of the principal and their summary. Every call needs the owner, admin or accountant role of the
/// tenant (403 otherwise); reads need the read level of the module, changes the write level. Send an "Idempotency-Key" header to
/// make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/enasarco")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerEnasarcoController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the parameters of the tenant, latest year first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parameters.</returns>
    [HttpGet("parameters", Name = "general-ledger.enasarco.parameters")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EnasarcoParameterDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Parameters(CancellationToken cancellationToken)
    {
        var parameters = await mediator.Send(new ListEnasarcoParametersQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(parameters));
    }

    /// <summary>
    /// Saves the parameters of a year and an agent type, replacing the figures that were saved.
    /// </summary>
    /// <param name="body">The year, agent type and figures.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parameters.</returns>
    [HttpPut("parameters", Name = "general-ledger.enasarco.save-parameter")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EnasarcoParameterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveParameter([FromBody] JsonElement body, [FromServices] IValidator<SaveEnasarcoParameterCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SaveEnasarcoParameterPayload.Parse(body).ToCommandAsync(validator, cancellationToken).ConfigureAwait(false);
        var parameter = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.enasarco_parameter_saved", "ENASARCO parameters saved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(parameter, message));
    }

    /// <summary>
    /// Lists the statements of the principal of a quarter ("year" and "quarter" are required).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statements.</returns>
    [HttpGet("principal-statements", Name = "general-ledger.enasarco.principal-statements")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EnasarcoPrincipalStatementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PrincipalStatements(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var year = reader.ReadInt("year");
        var quarter = reader.ReadInt("quarter");
        reader.ThrowIfInvalid();
        var statements = await mediator.Send(new ListEnasarcoPrincipalStatementsQuery(year, quarter), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statements));
    }

    /// <summary>
    /// Generates the statements of the principal of a quarter for the agents that do not have one, and books the principal share.
    /// </summary>
    /// <param name="body">The "year", "quarter", "agent_type" and "agent_types".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statements of the quarter.</returns>
    [HttpPost("principal-statements", Name = "general-ledger.enasarco.generate-principal-statement")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EnasarcoPrincipalStatementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GeneratePrincipalStatement([FromBody] JsonElement body, [FromServices] IValidator<GenerateEnasarcoPrincipalStatementsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GenerateEnasarcoPrincipalStatementsPayload.Parse(body).ToCommandAsync(validator, cancellationToken).ConfigureAwait(false);
        var statements = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.enasarco_statements_generated", "ENASARCO statements generated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statements, message));
    }

    /// <summary>
    /// Gets the summary of a "year" (required), or of one "quarter" of it.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    [HttpGet("summary", Name = "general-ledger.enasarco.summary")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<EnasarcoSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Summary(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var year = reader.ReadInt("year");
        var quarter = reader.ReadInt("quarter");
        reader.ThrowIfInvalid();
        var summary = await mediator.Send(new GetEnasarcoSummaryQuery(year, quarter), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary));
    }
}
