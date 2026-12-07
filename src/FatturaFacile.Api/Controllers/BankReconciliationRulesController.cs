// <copyright file="BankReconciliationRulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Banking;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Banking.Rules;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The rules that file the statement lines that pay no invoice (Laravel "BankReconciliationRuleController", module "treasury").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/banking/reconciliation-rules")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BankReconciliationRulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the rules by priority (grid protocol).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "banking.reconciliation-rules.index")]
    [ModuleAccess(BankStatementsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BankReconciliationRuleDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBankReconciliationRulesQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("banking.messages.rules_listed", "Reconciliation rules retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a rule. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The rule fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created rule.</returns>
    [HttpPost("", Name = "banking.reconciliation-rules.store")]
    [ModuleAccess(BankStatementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BankReconciliationRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateBankReconciliationRuleCommand> validator, CancellationToken cancellationToken)
    {
        var payload = BankReconciliationRulePayload.Parse(body);
        var rule = await mediator.Send(await payload.EnsureCreateAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("banking.messages.rule_created", "Reconciliation rule created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(rule, message));
    }

    /// <summary>
    /// Changes a rule: only the fields that are sent change.
    /// </summary>
    /// <param name="ruleId">The rule identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated rule.</returns>
    [HttpPut("{ruleId:guid}", Name = "banking.reconciliation-rules.update")]
    [HttpPatch("{ruleId:guid}")]
    [ModuleAccess(BankStatementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BankReconciliationRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid ruleId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateBankReconciliationRuleCommand> validator, CancellationToken cancellationToken)
    {
        var payload = BankReconciliationRulePayload.Parse(body);
        var rule = await mediator.Send(await payload.EnsureUpdateAsync(ruleId, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("banking.messages.rule_updated", "Reconciliation rule updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rule, message));
    }

    /// <summary>
    /// Deletes a rule. The lines it categorised keep their category.
    /// </summary>
    /// <param name="ruleId">The rule identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation.</returns>
    [HttpDelete("{ruleId:guid}", Name = "banking.reconciliation-rules.destroy")]
    [ModuleAccess(BankStatementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid ruleId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteBankReconciliationRuleCommand(ruleId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("banking.messages.rule_deleted", "Reconciliation rule deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
