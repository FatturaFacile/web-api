// <copyright file="CustomsDeclarationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Customs;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Customs;
using FatturaFacile.Application.Customs.Documents;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The import, export and transit declarations (Laravel "DeclarationController", module "customs").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/customs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomsDeclarationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CustomsSettingsController.Module;

    /// <summary>Lists the tariff lines used before, most recent first, to reuse them.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("tariff-history", Name = "customs.tariff-history")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomsTariffHistoryDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> TariffHistory(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListCustomsTariffHistoryQuery(
            query.ReadText("search"),
            query.ReadText("commodity_code"),
            query.ReadText("origin_country"),
            query.ReadGuid("consignee_contact_id"),
            GridRequestReader.Read(Request.Query));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "customs.message.tariff_history_listed", "Tariff lines retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the declarations, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("declarations", Name = "customs.declarations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomsDeclarationDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListCustomsDeclarationsQuery(
            query.ReadText("declaration_type"),
            query.ReadText("status"),
            query.ReadText("mrn"),
            query.ReadText("customs_regime"),
            GridRequestReader.Read(Request.Query));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "customs.message.declarations_listed", "Customs declarations retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a draft declaration with its lines. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("declarations", Name = "customs.declarations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsDeclarationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveCustomsDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsPayload.DeclarationAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a draft from a delivery note. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("declarations/from-delivery-note", Name = "customs.declarations.from-delivery-note")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsDeclarationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> FromDeliveryNote([FromBody] JsonElement body, [FromServices] IValidator<CreateCustomsDeclarationFromDeliveryNoteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsPayload.FromDeliveryNoteAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows a declaration with its lines.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("declarations/{id:guid}", Name = "customs.declarations.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomsDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomsDeclarationQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.declaration_loaded", "Customs declaration retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a declaration not yet sent: it goes back to draft, and lines, when sent, replace the existing ones.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("declarations/{id:guid}", Name = "customs.declarations.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveCustomsDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsPayload.DeclarationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.declaration_updated", "Customs declaration updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a declaration never sent to customs.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("declarations/{id:guid}", Name = "customs.declarations.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCustomsDeclarationCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Checks a declaration against the code tables and the e-dec schema; without errors it becomes validated.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("declarations/{id:guid}/validate", Name = "customs.declarations.validate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsValidationResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Validate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ValidateCustomsDeclarationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.declaration_validated", "Customs declaration checked.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adds to a declaration a line copied from an earlier one, without its masses and values.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="itemId">The line to copy.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("declarations/{id:guid}/items/reuse/{itemId:guid}", Name = "customs.declarations.items.reuse")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReuseItem(Guid id, Guid itemId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReuseCustomsDeclarationItemCommand(id, itemId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.item_reused", "Tariff line added.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Hands a validated declaration to the customs channel of the company.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("declarations/{id:guid}/submit", Name = "customs.declarations.submit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SubmitCustomsDeclarationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.declaration_submitted", "Customs declaration submitted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Cancels a declaration customs has not accepted.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("declarations/{id:guid}/cancel", Name = "customs.declarations.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelCustomsDeclarationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.declaration_cancelled", "Customs declaration cancelled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows the message for customs of a declaration, in the format of the channel of the company.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The XML message, or JSON on the AIDA channel.</returns>
    [HttpGet("declarations/{id:guid}/message", Name = "customs.declarations.message")]
    [ModuleAccess(Module)]
    [Produces("application/xml", "application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Message(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomsDeclarationMessageQuery(id), cancellationToken).ConfigureAwait(false);
        return Content(result.Content, result.ContentType);
    }

    /// <summary>Downloads the internal PDF copy of a declaration; it is not a customs document.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("declarations/{id:guid}/pdf", Name = "customs.declarations.pdf")]
    [ModuleAccess(Module)]
    [Produces("application/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Pdf(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetCustomsDocumentQuery(id, CustomsDocumentKinds.Declaration), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private async Task<IActionResult> CreatedAsync(CustomsDeclarationDto result, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("customs.message.declaration_created", "Customs declaration created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
