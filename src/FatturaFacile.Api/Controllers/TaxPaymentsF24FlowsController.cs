// <copyright file="TaxPaymentsF24FlowsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TaxPayments;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.TaxPayments;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Compilation, export, quietanza and ravvedimento operoso of the F24 delegations (Laravel "TaxF24Controller" and "TaxRavvedimentoController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Produces("application/json")]
[Route("api/v{version:apiVersion}/tax-payments")]
[RequireTenantContext]
public sealed class TaxPaymentsF24FlowsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "tax_payments";

    /// <summary>Compiles the periodic F24 from the ERP. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("f24/compile", Name = "tax-payments.f24.compile")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxF24CompilationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Compile([FromBody] JsonElement body, [FromServices] IValidator<CompileTaxF24Command> validator, CancellationToken cancellationToken)
    {
        var command = await TaxPaymentFlowPayload.CompileAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("f24_compiled", "F24 compiled.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Generates the PDF and the telematic flow of a validated delegation.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("f24/{id:guid}/export", Name = "tax-payments.f24.export")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxF24Dto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Export(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExportTaxF24Command(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("f24_exported", "F24 package generated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the PDF, the quietanza or the telematic flow.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="kind">"pdf", "quietanza" or "telematic".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("f24/{id:guid}/download/{kind}", Name = "tax-payments.f24.download")]
    [ModuleAccess(Module)]
    [Produces("application/pdf", "text/plain", "application/xml")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, string kind, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadTaxF24Query(id, kind), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "private, no-store";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Registers the quietanza and posts the payment.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="receipt">The receipt.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("f24/{id:guid}/quietanza", Name = "tax-payments.f24.quietanza")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<TaxF24Dto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Quietanza(Guid id, [FromForm(Name = "receipt")] IFormFile? receipt, [FromServices] IValidator<ReconcileTaxF24Command> validator, CancellationToken cancellationToken)
    {
        var form = TreasuryFilingPayload.ToJson(await Request.ReadFormAsync(cancellationToken).ConfigureAwait(false));
        var upload = await TreasuryFilingPayload.UploadAsync(receipt, cancellationToken).ConfigureAwait(false);
        var command = await TaxPaymentFlowPayload.ReconcileAsync(id, form, upload, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("f24_reconciled", "Quietanza registered.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adds the ravvedimento operoso rows to an editable delegation.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("f24/{id:guid}/ravvedimento", Name = "tax-payments.f24.ravvedimento")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxF24Dto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Apply(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ApplyTaxRavvedimentoCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxPaymentFlowPayload.ApplyRavvedimentoAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("ravvedimento_applied", "Ravvedimento added to the F24.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Stores a ravvedimento calculation.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("ravvedimento", Name = "tax-payments.ravvedimento.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxRavvedimentoCalculationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<StoreTaxRavvedimentoCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxPaymentFlowPayload.StoreRavvedimentoAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("ravvedimento_simulated", "Ravvedimento calculated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Simulates a ravvedimento without storing it.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("ravvedimento/simulate", Name = "tax-payments.ravvedimento.simulate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxRavvedimentoSimulationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Simulate([FromBody] JsonElement body, [FromServices] IValidator<SimulateTaxRavvedimentoQuery> validator, CancellationToken cancellationToken)
    {
        var query = await TaxPaymentFlowPayload.SimulateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("ravvedimento_simulated", "Ravvedimento calculated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("TAXPAY.MSG." + key, fallback, cancellationToken);
}
