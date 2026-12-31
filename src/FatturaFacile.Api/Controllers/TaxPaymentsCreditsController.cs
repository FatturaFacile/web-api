// <copyright file="TaxPaymentsCreditsController.cs" company="Fattura Facile">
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

/// <summary>The drawer of the tax credits available for horizontal offset (Laravel "TaxCreditController", module "tax_payments").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/tax-payments/credits")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TaxPaymentsCreditsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "tax_payments";

    /// <summary>Lists the tax credits, newest year first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "tax-payments.credits.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TaxCreditDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTaxCreditsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "TAXPAY.MSG.listed", "List loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The credits that can be offset on a day ("on", today by default) with the accrued, used and residual totals.</summary>
    /// <param name="on">The day, "yyyy-MM-dd".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("drawer", Name = "tax-payments.credits.drawer")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TaxCreditDrawerDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Drawer([FromQuery] string? on, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTaxCreditDrawerQuery(on), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a tax credit. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("", Name = "tax-payments.credits.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxCreditDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveTaxCreditCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxPaymentPayload.CreditAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("credit_saved", "Tax credit saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a tax credit.</summary>
    /// <param name="id">The credit.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "tax-payments.credits.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxCreditDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveTaxCreditCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxPaymentPayload.CreditAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("credit_saved", "Tax credit saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a credit that no F24 uses.</summary>
    /// <param name="id">The credit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "tax-payments.credits.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteTaxCreditCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("credit_deleted", "Tax credit deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("TAXPAY.MSG." + key, fallback, cancellationToken);
}
