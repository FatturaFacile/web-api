// <copyright file="TaxPaymentsF24Controller.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Intrastat;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TaxPayments;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.TaxPayments;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The Modello F24 delegations of the tax payment compliance module (Laravel "F24DelegationController", module "tax_payments").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/tax-payments/f24")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TaxPaymentsF24Controller(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "tax_payments";

    /// <summary>Lists the delegations, latest due date first.</summary>
    /// <param name="status">Only this status.</param>
    /// <param name="transmissionChannel">Only this channel.</param>
    /// <param name="from">The first due date.</param>
    /// <param name="to">The last due date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "tax-payments.f24.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TaxF24Dto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery] string? status, [FromQuery(Name = "transmission_channel")] string? transmissionChannel, [FromQuery] string? from, [FromQuery] string? to, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTaxF24Query(GridRequestReader.Read(Request.Query), status, transmissionChannel, from, to), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "TAXPAY.MSG.listed", "List loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a delegation; the header defaults to the fiscal profile. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("", Name = "tax-payments.f24.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxF24Dto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveTaxF24Command> validator, CancellationToken cancellationToken)
    {
        var command = await TaxPaymentPayload.F24Async(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("f24_saved", "F24 delegation saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a delegation with its open issues.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "tax-payments.f24.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TaxF24DetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTaxF24Query(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes an editable delegation; lines that are sent replace the stored ones.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "tax-payments.f24.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxF24Dto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveTaxF24Command> validator, CancellationToken cancellationToken)
    {
        var command = await TaxPaymentPayload.F24Async(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("f24_saved", "F24 delegation saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes an editable delegation and releases its credits.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "tax-payments.f24.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteTaxF24Command(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("f24_deleted", "F24 delegation deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Checks a delegation against the catalogue rules and the offset checks.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/validate", Name = "tax-payments.f24.validate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxF24ValidationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Check(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ValidateTaxF24Command(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("f24_validated", "F24 delegation validated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("TAXPAY.MSG." + key, fallback, cancellationToken);
}
