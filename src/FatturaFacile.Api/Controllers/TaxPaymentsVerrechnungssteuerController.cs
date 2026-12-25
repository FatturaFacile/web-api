// <copyright file="TaxPaymentsVerrechnungssteuerController.cs" company="Fattura Facile">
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

/// <summary>The Swiss Verrechnungssteuer: declarations, refund claims and deadlines (Laravel "VerrechnungssteuerController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Produces("application/json")]
[Route("api/v{version:apiVersion}/tax-payments/swiss/verrechnungssteuer")]
[RequireTenantContext]
public sealed class TaxPaymentsVerrechnungssteuerController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "tax_payments";

    /// <summary>Computes the tax and the deadlines of a benefit without storing anything.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("preview", Name = "tax-payments.vst.preview")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxVstPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview([FromBody] JsonElement body, [FromServices] IValidator<PreviewTaxVstQuery> validator, CancellationToken cancellationToken)
    {
        var query = await TaxVstPayload.PreviewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("vst_computed", "Withholding tax computed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the open payment and refund claim deadlines, nearest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("deadlines", Name = "tax-payments.vst.deadlines")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TaxVstDeadlineDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Deadlines(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTaxVstDeadlinesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("listed", "List loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the declarations.</summary>
    /// <param name="status">Only this status.</param>
    /// <param name="taxYear">Only this year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("declarations", Name = "tax-payments.vst.declarations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TaxVstDeclarationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Declarations([FromQuery] string? status, [FromQuery(Name = "tax_year")] int? taxYear, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTaxVstDeclarationsQuery(GridRequestReader.Read(Request.Query), status, taxYear), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "TAXPAY.MSG.listed", "List loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Declares a taxable benefit (form 103 or 102). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("declarations", Name = "tax-payments.vst.declarations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxVstDeclarationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreDeclaration([FromBody] JsonElement body, [FromServices] IValidator<CreateTaxVstDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxVstPayload.DeclarationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("vst_declaration_created", "Withholding tax declaration created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a declaration.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("declarations/{id:guid}", Name = "tax-payments.vst.declarations.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TaxVstDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowDeclaration(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTaxVstDeclarationQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Marks a declaration as filed with the ESTV.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("declarations/{id:guid}/declare", Name = "tax-payments.vst.declarations.declare")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxVstDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Declare(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeclareTaxVstDeclarationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("vst_declared", "Declaration filed with the ESTV.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records the payment of the tax to the ESTV.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("declarations/{id:guid}/payment", Name = "tax-payments.vst.declarations.payment")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxVstDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pay(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PayTaxVstDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxVstPayload.PaymentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("vst_paid", "Tax payment recorded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the refund claims (form 25).</summary>
    /// <param name="status">Only this status.</param>
    /// <param name="taxYear">Only this year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("refund-claims", Name = "tax-payments.vst.claims.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TaxVstRefundClaimDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Claims([FromQuery] string? status, [FromQuery(Name = "tax_year")] int? taxYear, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTaxVstRefundClaimsQuery(GridRequestReader.Read(Request.Query), status, taxYear), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "TAXPAY.MSG.listed", "List loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Prepares a refund claim. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("refund-claims", Name = "tax-payments.vst.claims.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxVstRefundClaimDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreClaim([FromBody] JsonElement body, [FromServices] IValidator<CreateTaxVstRefundClaimCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxVstPayload.ClaimAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("vst_claim_created", "Refund claim prepared.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a refund claim.</summary>
    /// <param name="id">The claim.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("refund-claims/{id:guid}", Name = "tax-payments.vst.claims.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TaxVstRefundClaimDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowClaim(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTaxVstRefundClaimQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Files a refund claim; refused once it has expired.</summary>
    /// <param name="id">The claim.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("refund-claims/{id:guid}/file", Name = "tax-payments.vst.claims.file")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxVstRefundClaimDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> FileClaim(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new FileTaxVstRefundClaimCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("vst_claim_filed", "Refund claim filed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records the refund received from the ESTV.</summary>
    /// <param name="id">The claim.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("refund-claims/{id:guid}/refund", Name = "tax-payments.vst.claims.refund")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxVstRefundClaimDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Refund(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RefundTaxVstClaimCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxVstPayload.RefundAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("vst_claim_refunded", "Refund recorded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("TAXPAY.MSG." + key, fallback, cancellationToken);
}
