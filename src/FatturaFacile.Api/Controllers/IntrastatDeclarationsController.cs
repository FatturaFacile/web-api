// <copyright file="IntrastatDeclarationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Intrastat;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Intrastat;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The INTRASTAT declarations (Laravel "DeclarationController", module "intrastat").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/intrastat/declarations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IntrastatDeclarationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = IntrastatCodesController.Module;

    /// <summary>Lists the declarations, newest period first; the "flow", "year" and "status" query values narrow the list.</summary>
    /// <param name="flow">Only the declarations of this flow.</param>
    /// <param name="year">Only the declarations of this year.</param>
    /// <param name="status">Only the declarations in this status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "intrastat.declarations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<IntrastatDeclarationDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery] string? flow, [FromQuery] int? year, [FromQuery] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListIntrastatDeclarationsQuery(GridRequestReader.Read(Request.Query), flow, year, status), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "intrastat.message.declarations_listed", "INTRA declarations retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates an empty draft declaration; flow, year, periodicity and period are required, and the next free reference number is used
    /// when none is sent. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("", Name = "intrastat.declarations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntrastatDeclarationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveIntrastatDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntrastatPayload.DeclarationAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("intrastat.message.declaration_created", "INTRA declaration created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>
    /// Creates a draft declaration of a period and fills it from the posted invoices (sales) or the received invoices (purchases) whose
    /// partner is in another member state; the report of the generation is kept in the declaration. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("generate", Name = "intrastat.declarations.generate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntrastatDeclarationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Generate([FromBody] JsonElement body, [FromServices] IValidator<GenerateIntrastatDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntrastatPayload.GenerateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("intrastat.message.declaration_generated", "INTRA declaration generated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a declaration with its lines and the total of each section.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "intrastat.declarations.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntrastatDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetIntrastatDeclarationQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("intrastat.message.declaration_loaded", "INTRA declaration retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a declaration that was not submitted; a field that is not sent keeps its value, and the flow cannot change.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "intrastat.declarations.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntrastatDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveIntrastatDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntrastatPayload.DeclarationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("intrastat.message.declaration_updated", "INTRA declaration updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a declaration that was not submitted, with its lines.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("{id:guid}", Name = "intrastat.declarations.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteIntrastatDeclarationCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>
    /// Checks a declaration that was not submitted and marks it as validated; a declaration with issues is refused with a 422 that
    /// lists them by field. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/validate", Name = "intrastat.declarations.validate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntrastatDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Check(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ValidateIntrastatDeclarationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("intrastat.message.declaration_validated", "INTRA declaration validated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Records that a validated declaration was submitted to the customs agency, with the protocol number it gave; the declaration is
    /// locked from then on. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The declaration.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/submit", Name = "intrastat.declarations.submit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntrastatDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Submit(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SubmitIntrastatDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntrastatPayload.SubmitAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("intrastat.message.declaration_submitted", "INTRA declaration submitted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
