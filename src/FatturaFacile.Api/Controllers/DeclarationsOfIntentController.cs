// <copyright file="DeclarationsOfIntentController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Invoicing;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.DeclarationsOfIntent;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The declarations of intent ("lettere d'intento") that let a habitual exporter trade without VAT up to a ceiling (Laravel
/// "DeclarationOfIntentController", module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/declarations-of-intent")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DeclarationsOfIntentController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the declarations ("contact_id", "direction" and "year" filters, grid protocol), most recently received first.
    /// </summary>
    /// <param name="contactId">Restricts the declarations to a customer or supplier.</param>
    /// <param name="direction">The exact direction filter.</param>
    /// <param name="year">The exact year filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "invoicing.declarations-of-intent.index")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DeclarationOfIntentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "contact_id")] string? contactId, [FromQuery] string? direction, [FromQuery] string? year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDeclarationsOfIntentQuery(GridRequestReader.Read(Request.Query), QueryGuids.Read(contactId), direction, year), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("declarations_of_intent.messages.listed", "Declarations of intent retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Records a declaration of intent. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The declaration fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created declaration.</returns>
    [HttpPost("", Name = "invoicing.declarations-of-intent.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DeclarationOfIntentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveDeclarationOfIntentCommand> validator, CancellationToken cancellationToken)
    {
        var payload = DeclarationOfIntentPayload.Parse(body);
        var declaration = await mediator.Send(await payload.EnsureTypesAsync(id: null, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("declarations_of_intent.messages.created", "Declaration of intent created", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("invoicing.declarations-of-intent.show", new { id = declaration.Id, version = "1" }, ApiResponse.Success(declaration, message));
    }

    /// <summary>
    /// Totals the declarations of a year per direction.
    /// </summary>
    /// <param name="year">The year (required, 2000 to 2100).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The annual summary.</returns>
    [HttpGet("summary", Name = "invoicing.declarations-of-intent.summary")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<DeclarationOfIntentSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Summary([FromQuery] string? year, CancellationToken cancellationToken)
    {
        var summary = await mediator.Send(new GetDeclarationOfIntentSummaryQuery(year), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("declarations_of_intent.messages.summary", "Declarations of intent summary retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, message));
    }

    /// <summary>
    /// Gets a declaration of intent.
    /// </summary>
    /// <param name="id">The declaration identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The declaration.</returns>
    [HttpGet("{id:guid}", Name = "invoicing.declarations-of-intent.show")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<DeclarationOfIntentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var declaration = await mediator.Send(new GetDeclarationOfIntentQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("declarations_of_intent.messages.retrieved", "Declaration of intent retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(declaration, message));
    }

    /// <summary>
    /// Rewrites a declaration of intent; the ceiling cannot go below the amount already consumed.
    /// </summary>
    /// <param name="id">The declaration identifier.</param>
    /// <param name="body">The declaration fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated declaration.</returns>
    [HttpPut("{id:guid}", Name = "invoicing.declarations-of-intent.update")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DeclarationOfIntentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveDeclarationOfIntentCommand> validator, CancellationToken cancellationToken)
    {
        var payload = DeclarationOfIntentPayload.Parse(body);
        var declaration = await mediator.Send(await payload.EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("declarations_of_intent.messages.updated", "Declaration of intent updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(declaration, message));
    }

    /// <summary>
    /// Deletes a declaration of intent that was never consumed.
    /// </summary>
    /// <param name="id">The declaration identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer.</returns>
    [HttpDelete("{id:guid}", Name = "invoicing.declarations-of-intent.destroy")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteDeclarationOfIntentCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
