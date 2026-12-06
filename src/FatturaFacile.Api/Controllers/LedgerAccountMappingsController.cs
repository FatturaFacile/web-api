// <copyright file="LedgerAccountMappingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.Mappings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The cross-standard account mappings (Laravel "AccountMappingController", module "ledger"). Reading needs the read level of the
/// module, every change the write level.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/account-mappings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerAccountMappingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the mappings ("source_account_id", "source_standard", "target_standard", "is_active"); the list is not paged. The
    /// incoming mappings and the mappings grouped by standard are returned in "meta".
    /// </summary>
    /// <param name="sourceAccountId">The source account filter; also selects the incoming mappings.</param>
    /// <param name="sourceStandard">The source standard filter.</param>
    /// <param name="targetStandard">The target standard filter.</param>
    /// <param name="isActive">The active flag filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The mappings.</returns>
    [HttpGet(Name = "general-ledger.account-mappings.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LedgerAccountMappingDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "source_account_id")] Guid? sourceAccountId,
        [FromQuery(Name = "source_standard")] string? sourceStandard,
        [FromQuery(Name = "target_standard")] string? targetStandard,
        [FromQuery(Name = "is_active")] string? isActive,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListLedgerAccountMappingsQuery(sourceAccountId, sourceStandard, targetStandard, QueryFlags.Parse(isActive)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.mappings_retrieved", "Account mappings retrieved successfully", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["incoming"] = result.Incoming,
            ["tree"] = result.Tree,
        };
        return Ok(ApiResponse.Success(result.Mappings, message, meta));
    }

    /// <summary>
    /// Creates a mapping. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The mapping fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created mapping.</returns>
    [HttpPost(Name = "general-ledger.account-mappings.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LedgerAccountMappingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveLedgerAccountMappingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LedgerAccountMappingPayload.Parse(body).EnsureTypesAsync(id: null, validator, cancellationToken).ConfigureAwait(false);
        var mapping = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.mapping_created", "Account mapping created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(mapping, message));
    }

    /// <summary>
    /// Creates the default mappings of the chart templates for the accounts of the company, skipping the ones that exist
    /// ("source_standard" in the query or the body limits the seeding to one template).
    /// </summary>
    /// <param name="sourceStandard">The template key from the query string.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of created mappings.</returns>
    [HttpPost("seed-defaults", Name = "general-ledger.account-mappings.seed-defaults")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> SeedDefaults(
        [FromQuery(Name = "source_standard")] string? sourceStandard,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var fromBody = reader.ReadString(JsonBody.OrEmpty(body), "source_standard").Value;
        var created = await mediator.Send(new SeedDefaultLedgerMappingsCommand(string.IsNullOrWhiteSpace(sourceStandard) ? fromBody : sourceStandard), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.mappings_seeded", "Default account mappings created successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(new { created }, message));
    }

    /// <summary>
    /// Replaces a mapping.
    /// </summary>
    /// <param name="id">The mapping identifier.</param>
    /// <param name="body">The mapping fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated mapping.</returns>
    [HttpPut("{id:guid}", Name = "general-ledger.account-mappings.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LedgerAccountMappingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveLedgerAccountMappingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LedgerAccountMappingPayload.Parse(body).EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var mapping = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.mapping_updated", "Account mapping updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(mapping, message));
    }

    /// <summary>
    /// Deletes a mapping.
    /// </summary>
    /// <param name="id">The mapping identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "general-ledger.account-mappings.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteLedgerAccountMappingCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.mapping_deleted", "Account mapping deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
