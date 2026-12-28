// <copyright file="CustomFieldsController.cs" company="Fattura Facile">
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

/// <summary>The forms, layouts, formulas and references of the custom fields.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="texts">The localised messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CustomFieldRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomFieldsController(ISender mediator, CustomFieldTexts texts) : ControllerBase
{
    /// <summary>Reads the texts and lists of the module.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpGet("dictionary", Name = "getCustomFieldDictionary")]
    [ModuleAccess(CustomFieldRoutes.Module)]
    [ProducesResponseType<ApiResponse<CustomFieldDictionaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCustomFieldDictionary(
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomFieldDictionaryQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("loaded", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Reads what the form of an entity renders.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpGet("forms/{entity}", Name = "getCustomFieldForm")]
    [ModuleAccess(CustomFieldRoutes.Module)]
    [ProducesResponseType<ApiResponse<CustomFieldFormDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCustomFieldForm(
        string entity,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomFieldFormQuery(entity), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("loaded", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Evaluates a formula against sample values.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpPost("formula/evaluate", Name = "evaluateCustomFieldFormula")]
    [ModuleAccess(CustomFieldRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomFieldFormulaResultDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> EvaluateCustomFieldFormula(
        [FromBody] JsonElement body,
        [FromServices] IValidator<EvaluateCustomFieldFormulaQuery> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = await reader.EnsureTypesAsync(
            new EvaluateCustomFieldFormulaQuery(
                reader.ReadString(body, "entity_type").Value,
                reader.ReadString(body, "expression").Value,
                reader.ReadStructure(body, "context").Value),
            validator,
            cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("formula_evaluated", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Searches the records a reference field can point to.</summary>
    /// <param name="target">The target.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpGet("references/{target}", Name = "searchCustomFieldReferences")]
    [ModuleAccess(CustomFieldRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomFieldReferenceDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchCustomFieldReferences(
        string target,
        CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var result = await mediator.Send(new SearchCustomFieldReferencesQuery(target, reader.ReadText("q"), reader.ReadInt("limit")), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("listed", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Reads the form layout of an entity.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpGet("layouts/{entity}", Name = "getCustomFieldLayout")]
    [ModuleAccess(CustomFieldRoutes.Module)]
    [ProducesResponseType<ApiResponse<CustomFieldLayoutViewDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCustomFieldLayout(
        string entity,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomFieldLayoutQuery(entity), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("loaded", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Saves the form layout of an entity.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpPut("layouts/{entity}", Name = "saveCustomFieldLayout")]
    [ModuleAccess(CustomFieldRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomFieldLayoutViewDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> SaveCustomFieldLayout(
        string entity,
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveCustomFieldLayoutCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await CustomFieldLayoutPayload.ReadAsync(entity, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("layout_saved", cancellationToken).ConfigureAwait(false)));
    }
}
