// <copyright file="BillsPortfolioSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BillsPortfolio;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.BillsPortfolio.AccountDefaults;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.BillsPortfolio.StampRules;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The configuration of the portfolio, module "bills_portfolio" (Laravel "SettingsController"): the stamp duty rules and the ledger
/// accounts of the posting roles.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/bills-portfolio")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BillsPortfolioSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = BillsPortfolioController.Module;

    /// <summary>Lists the global and company stamp duty rules.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    [HttpGet("stamp-rules", Name = "portfolio.stamp-rules.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<StampRuleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> StampRules(CancellationToken cancellationToken)
    {
        var rules = await mediator.Send(new ListStampRulesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bills_portfolio.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rules, message));
    }

    /// <summary>Creates a stamp duty rule of the company. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The rule.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the rule.</returns>
    [HttpPost("stamp-rules", Name = "portfolio.stamp-rules.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StampRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateStampRule([FromBody] JsonElement body, [FromServices] IValidator<CreateStampRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BillsPortfolioPayload.CreateStampRuleAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bills_portfolio.messages.stamp_rule_saved", "The stamp duty rule was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(rule, message));
    }

    /// <summary>Changes a stamp duty rule of the company; the global rules are read-only.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed rule.</returns>
    [HttpPut("stamp-rules/{id:guid}", Name = "portfolio.stamp-rules.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StampRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateStampRule(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateStampRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BillsPortfolioPayload.UpdateStampRuleAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bills_portfolio.messages.stamp_rule_saved", "The stamp duty rule was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rule, message));
    }

    /// <summary>Lists the ledger account of every posting role.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts.</returns>
    [HttpGet("account-defaults", Name = "portfolio.accounts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AccountDefaultDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AccountDefaults(CancellationToken cancellationToken)
    {
        var accounts = await mediator.Send(new ListAccountDefaultsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bills_portfolio.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(accounts, message));
    }

    /// <summary>Points a posting role at another ledger account of the company.</summary>
    /// <param name="role">The posting role.</param>
    /// <param name="body">The account.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account of the role.</returns>
    [HttpPut("account-defaults/{role}", Name = "portfolio.accounts.save")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AccountDefaultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveAccountDefault(string role, [FromBody] JsonElement body, [FromServices] IValidator<SaveAccountDefaultCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BillsPortfolioPayload.SaveAccountDefaultAsync(role, body, validator, cancellationToken).ConfigureAwait(false);
        var account = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bills_portfolio.messages.account_default_saved", "The ledger account was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(account, message));
    }
}
