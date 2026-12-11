// <copyright file="GoodsReceivingSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.GoodsReceiving;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.GoodsReceiving.Settings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The delivery tolerance settings and the incoming quality-control protocols, module "procurement" (Laravel
/// "GoodsReceivingSettingsController"). Everyone with access reads them; saving and removing belong to the buyers (owner, admin
/// and procurement manager).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/goods-receipts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GoodsReceivingSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the tolerance settings; the company default in force is in the meta "effective_tenant_default".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet("tolerance-settings", Name = "goods-receiving.tolerances.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ToleranceSettingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Tolerances(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListToleranceSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("goods_receiving.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["effective_tenant_default"] = result.EffectiveTenantDefault };
        return Ok(ApiResponse.Success(result.Items, message, meta));
    }

    /// <summary>Saves the tolerance of a scope (buyers only).</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved setting.</returns>
    [HttpPut("tolerance-settings", Name = "goods-receiving.tolerances.save")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ToleranceSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveTolerance([FromBody] JsonElement body, [FromServices] IValidator<SaveToleranceSettingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GoodsReceivingPayload.ToleranceAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var setting = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("goods_receiving.messages.settings_saved", "The settings were saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(setting, message));
    }

    /// <summary>Removes a tolerance setting (buyers only); the company default cannot be removed.</summary>
    /// <param name="id">The setting identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty success envelope.</returns>
    [HttpDelete("tolerance-settings/{id:guid}", Name = "goods-receiving.tolerances.delete")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DeleteTolerance(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteToleranceSettingCommand(id), cancellationToken).ConfigureAwait(false);
        return await RemovedAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the incoming quality-control protocols.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The protocols.</returns>
    [HttpGet("qc-rules", Name = "goods-receiving.qc-rules.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<QcRuleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> QcRules(CancellationToken cancellationToken)
    {
        var rules = await mediator.Send(new ListQcRulesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("goods_receiving.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rules, message));
    }

    /// <summary>Saves the incoming quality-control protocol of a scope (buyers only).</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved protocol.</returns>
    [HttpPut("qc-rules", Name = "goods-receiving.qc-rules.save")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QcRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveQcRule([FromBody] JsonElement body, [FromServices] IValidator<SaveQcRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GoodsReceivingPayload.QcRuleAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("goods_receiving.messages.settings_saved", "The settings were saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rule, message));
    }

    /// <summary>Removes an incoming quality-control protocol (buyers only).</summary>
    /// <param name="id">The protocol identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty success envelope.</returns>
    [HttpDelete("qc-rules/{id:guid}", Name = "goods-receiving.qc-rules.delete")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteQcRule(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteQcRuleCommand(id), cancellationToken).ConfigureAwait(false);
        return await RemovedAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> RemovedAsync(CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("goods_receiving.messages.settings_deleted", "The setting was removed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message: message));
    }
}
