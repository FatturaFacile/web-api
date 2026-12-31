// <copyright file="GovernanceSodController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Governance;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Governance;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>Segregation of duties: rules, violations and exceptions.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The response messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GovernanceRoutes.Root + "/sod")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GovernanceSodController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the segregation of duties rules.</summary>
    /// <param name="severity">"warn" or "block".</param>
    /// <param name="isActive">"1" or "0"; empty for all.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("rules", Name = "governance.sod.rules.index")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GovSodRuleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ListRules([FromQuery] string? severity, [FromQuery(Name = "is_active")] string? isActive, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListGovSodRulesQuery(severity, isActive), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.sod_rules_listed", "Segregation of duties rules loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Adds a rule.</summary>
    /// <param name="input">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("rules", Name = "governance.sod.rules.store")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovSodRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> CreateRule([FromBody] GovSodRuleInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateGovSodRuleCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("governance.messages.sod_rule_created", "Rule added.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Adopts the standard rules.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("rules/seed-defaults", Name = "governance.sod.rules.seed-defaults")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovSodSeedResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> SeedDefaults(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SeedGovSodRulesCommand(), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.sod_rules_seeded", "Standard rules adopted.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes a rule.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("rules/{id:guid}", Name = "governance.sod.rules.update")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovSodRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> UpdateRule(Guid id, [FromBody] GovSodRuleInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateGovSodRuleCommand(id, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.sod_rule_updated", "Rule updated.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a rule.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("rules/{id:guid}", Name = "governance.sod.rules.destroy")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> DeleteRule(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteGovSodRuleCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Tests an assignment against the rules without saving anything.</summary>
    /// <param name="input">The body.</param>
    /// <param name="userId">The member whose exceptions count.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("check", Name = "governance.sod.check")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovSodCheckResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Check([FromBody] GovSodCheckInput input, [FromQuery(Name = "user_id")] string? userId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CheckGovSodAssignmentQuery(input, userId), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.sod_checked", "Assignment checked.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the violations.</summary>
    /// <param name="status">The status.</param>
    /// <param name="ruleId">The rule.</param>
    /// <param name="userId">The member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("violations", Name = "governance.sod.violations.index")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GovSodViolationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ListViolations([FromQuery] string? status, [FromQuery(Name = "rule_id")] string? ruleId, [FromQuery(Name = "user_id")] string? userId, CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query);
        var result = await mediator.Send(new ListGovSodViolationsQuery(grid, status, ruleId, userId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("governance.messages.sod_violations_listed", "Violations loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Scans the memberships for conflicts.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("scan", Name = "governance.sod.scan")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [EnableRateLimiting(RateLimitingSettings.SensitiveSystemPolicy)]
    [ProducesResponseType<ApiResponse<GovSodScanResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Scan(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ScanGovSodCommand(), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.sod_scanned", "Memberships scanned.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the exceptions.</summary>
    /// <param name="userId">The member.</param>
    /// <param name="ruleId">The rule.</param>
    /// <param name="active">"1" for those neither revoked nor expired.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("exceptions", Name = "governance.sod.exceptions.index")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GovSodExceptionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ListExceptions([FromQuery(Name = "user_id")] string? userId, [FromQuery(Name = "rule_id")] string? ruleId, [FromQuery] string? active, CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query);
        var result = await mediator.Send(new ListGovSodExceptionsQuery(grid, userId, ruleId, GovernanceRoutes.IsTrue(active)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("governance.messages.sod_exceptions_listed", "Exceptions loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Grants an exception.</summary>
    /// <param name="input">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("exceptions", Name = "governance.sod.exceptions.store")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovSodExceptionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> GrantException([FromBody] GovSodExceptionInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GrantGovSodExceptionCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("governance.messages.sod_exception_granted", "Exception granted.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Revokes an exception.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("exceptions/{id:guid}/revoke", Name = "governance.sod.exceptions.revoke")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovSodExceptionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> RevokeException(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RevokeGovSodExceptionCommand(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.sod_exception_revoked", "Exception revoked.", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> AnswerAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
