// <copyright file="EbillHubBillersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PagoPaEbillHub;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PagoPaEbillHub;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The biller profiles of the eBill hub (Laravel "EbillBillerController", module "pagopa_ebill").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal/ebill/billers")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class EbillHubBillersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module of the PagoPA and eBill hub.</summary>
    public const string Module = "pagopa_ebill";

    /// <summary>Lists the biller profiles, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "ebill-hub.billers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EbillBillerDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListEbillBillersQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "ebill_hub.message.billers_listed", "Biller profiles retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a biller profile: biller_id and biller_name are required; the secrets (client_secret, signing_certificate_pem,
    /// private_key_pem, webhook_secret) are stored protected and never returned.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("", Name = "ebill-hub.billers.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillBillerDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveEbillBillerCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EbillHubPayload.BillerAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ebill_hub.message.biller_created", "Biller profile created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a biller profile.</summary>
    /// <param name="id">The biller profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "ebill-hub.billers.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<EbillBillerDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEbillBillerQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ebill_hub.message.biller_loaded", "Biller profile retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a biller profile; a field that is not sent keeps its value, and a secret sent as null is erased.</summary>
    /// <param name="id">The biller profile.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "ebill-hub.billers.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillBillerDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveEbillBillerCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EbillHubPayload.BillerAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ebill_hub.message.biller_updated", "Biller profile updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a biller profile with the subscriptions of its customers; its transmissions keep their history.</summary>
    /// <param name="id">The biller profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "ebill-hub.billers.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteEbillBillerCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ebill_hub.message.biller_deleted", "Biller profile deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Asks the network whether it answers and accepts the credentials of a biller profile; nothing is stored.</summary>
    /// <param name="id">The biller profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/test-connection", Name = "ebill-hub.billers.test-connection")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillBillerConnectionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> TestConnection(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TestEbillBillerConnectionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ebill_hub.message.connection_tested", "Connection tested.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
