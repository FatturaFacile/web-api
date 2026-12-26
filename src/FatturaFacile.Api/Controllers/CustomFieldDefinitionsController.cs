// <copyright file="CustomFieldDefinitionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CustomFields;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.CustomFields;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The custom fields of the company.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="texts">The localised messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CustomFieldRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomFieldDefinitionsController(ISender mediator, CustomFieldTexts texts) : ControllerBase
{
    /// <summary>Lists the custom fields; filter by entity_type and with_archived.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpGet("definitions", Name = "listCustomFieldDefinitions")]
    [ModuleAccess(CustomFieldRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomFieldDefinitionDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListCustomFieldDefinitions(
        CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var archived = reader.ReadText("with_archived");
        var query = new ListCustomFieldDefinitionsQuery(
            reader.ReadText("entity_type"),
            string.Equals(archived, "1", StringComparison.Ordinal) || string.Equals(archived, "true", StringComparison.OrdinalIgnoreCase));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("listed", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Creates a custom field.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpPost("definitions", Name = "createCustomFieldDefinition")]
    [ModuleAccess(CustomFieldRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomFieldDefinitionDto>>(StatusCodes.Status201Created)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> CreateCustomFieldDefinition(
        [FromBody] JsonElement body,
        [FromServices] IValidator<CreateCustomFieldDefinitionCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await CustomFieldDefinitionPayload.CreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await texts.MessageAsync("definition_saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reorders the fields of an entity.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpPost("definitions/reorder", Name = "reorderCustomFieldDefinitions")]
    [ModuleAccess(CustomFieldRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> ReorderCustomFieldDefinitions(
        [FromBody] JsonElement body,
        [FromServices] IValidator<ReorderCustomFieldDefinitionsCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await CustomFieldDefinitionPayload.ReorderAsync(body, validator, cancellationToken).ConfigureAwait(false);
        _ = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, await texts.MessageAsync("definition_saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Reads a custom field.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpGet("definitions/{id:guid}", Name = "getCustomFieldDefinition")]
    [ModuleAccess(CustomFieldRoutes.Module)]
    [ProducesResponseType<ApiResponse<CustomFieldDefinitionDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCustomFieldDefinition(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomFieldDefinitionQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("loaded", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes a custom field.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpPut("definitions/{id:guid}", Name = "updateCustomFieldDefinition")]
    [ModuleAccess(CustomFieldRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomFieldDefinitionDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> UpdateCustomFieldDefinition(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<UpdateCustomFieldDefinitionCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await CustomFieldDefinitionPayload.UpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("definition_saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Archives a custom field.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpDelete("definitions/{id:guid}", Name = "archiveCustomFieldDefinition")]
    [ModuleAccess(CustomFieldRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> ArchiveCustomFieldDefinition(
        Guid id,
        CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new ArchiveCustomFieldDefinitionCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, await texts.MessageAsync("definition_archived", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Restores an archived custom field.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpPost("definitions/{id:guid}/restore", Name = "restoreCustomFieldDefinition")]
    [ModuleAccess(CustomFieldRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomFieldDefinitionDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> RestoreCustomFieldDefinition(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RestoreCustomFieldDefinitionCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("definition_restored", cancellationToken).ConfigureAwait(false)));
    }
}
