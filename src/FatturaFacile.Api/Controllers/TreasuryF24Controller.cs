// <copyright file="TreasuryF24Controller.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.F24;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The Modello F24, module "treasury" (Laravel "F24CalendarController", "F24DelegationController" and "F24FlowController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/f24")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryF24Controller(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Lists the F24 deadlines of a year, moved to the next working day.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deadlines.</returns>
    [HttpGet("deadlines", Name = "treasury.f24.deadlines")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Deadlines([FromQuery(Name = "year")] string? year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetF24DeadlinesQuery(year), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_deadlines_retrieved", "F24 deadlines", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the tax codes, optionally of one section.</summary>
    /// <param name="section">The section.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The codes.</returns>
    [HttpGet("tax-codes", Name = "treasury.f24.tax-codes")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TaxCodes([FromQuery(Name = "section")] string? section, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListF24TaxCodesQuery(section), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_tax_codes_retrieved", "F24 tax codes", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Proposes the lines of the F24 paid in a month from the accounting modules.</summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proposal.</returns>
    [HttpGet("prefill", Name = "treasury.f24.prefill")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Prefill([FromQuery(Name = "year")] string? year, [FromQuery(Name = "month")] string? month, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PrefillF24Query(year, month), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_prefilled", "F24 prefill", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Computes the reduced penalty and legal interest lines of a late tax.</summary>
    /// <param name="body">The late tax.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    [HttpPost("ravvedimento", Name = "treasury.f24.ravvedimento")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ravvedimento([FromBody] JsonElement body, [FromServices] IValidator<PreviewF24RavvedimentoQuery> validator, CancellationToken cancellationToken)
    {
        var query = await TreasuryF24Payload.RavvedimentoAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_ravvedimento_computed", "Ravvedimento computed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the tax credits available for compensation.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The credits.</returns>
    [HttpGet("tax-credits", Name = "treasury.f24.tax-credits.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TaxCredits(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListF24TaxCreditsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_tax_credits_retrieved", "F24 tax credits", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the delegations, newest payment date first.</summary>
    /// <param name="status">The status to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delegations.</returns>
    [HttpGet("delegations", Name = "treasury.f24.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListF24DelegationsQuery(status), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_delegations_retrieved", "F24 delegations", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Stores a draft delegation. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The delegation.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the delegation.</returns>
    [HttpPost("delegations", Name = "treasury.f24.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateF24DelegationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryF24Payload.CreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_created", "F24 saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a delegation with its lines.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delegation and its lines.</returns>
    [HttpGet("delegations/{id:guid}", Name = "treasury.f24.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetF24DelegationQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_delegation_retrieved", "F24 delegation", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Replaces the data of a draft or validated delegation. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="body">The new data.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated delegation.</returns>
    [HttpPut("delegations/{id:guid}", Name = "treasury.f24.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateF24DelegationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryF24Payload.UpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_updated", "F24 updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a draft or validated delegation.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation.</returns>
    [HttpDelete("delegations/{id:guid}", Name = "treasury.f24.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteF24DelegationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_deleted", "F24 deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Checks a delegation; with format "entratel" also the formal checks of the telematic channel.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="format">The format.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The problems and the delegation.</returns>
    [HttpPost("delegations/{id:guid}/validate", Name = "treasury.f24.validate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Validate(Guid id, [FromQuery(Name = "format")] string? format, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ValidateF24DelegationCommand(id, format), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_validated", "F24 checked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Generates and stores the telematic file of a clean delegation. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delegation with the file hash.</returns>
    [HttpPost("delegations/{id:guid}/generate", Name = "treasury.f24.generate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Generate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GenerateF24FileCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_generated", "F24 file generated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Marks a generated delegation as paid. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The paid delegation.</returns>
    [HttpPost("delegations/{id:guid}/mark-paid", Name = "treasury.f24.mark-paid")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MarkPaid(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new MarkF24PaidCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_marked_paid", "F24 paid", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the telematic file; the header "X-Content-SHA256" carries its hash.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("delegations/{id:guid}/download", Name = "treasury.f24.download")]
    [ModuleAccess(Module)]
    [Produces("text/plain")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadF24FileQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers["X-Content-SHA256"] = file.Hash;
        return File(file.Content.ToArray(), "text/plain; charset=utf-8", file.FileName);
    }

    /// <summary>Downloads the printable summary of a delegation: a working paper, not the official form.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("delegations/{id:guid}/pdf", Name = "treasury.f24.pdf")]
    [ModuleAccess(Module)]
    [Produces("application/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Pdf(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetF24SummaryPdfQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), "application/pdf", file.FileName);
    }

    /// <summary>Runs the telematic checks and stores the Entratel flow. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("delegations/{id:guid}/export-entratel", Name = "treasury.f24.export-entratel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExportEntratel(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExportF24EntratelCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_exported", "F24 exported", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records that the exported flow was sent. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("delegations/{id:guid}/submit", Name = "treasury.f24.submit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Submit(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<SubmitF24Command> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryFilingPayload.SubmitAsync(id, body ?? default, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_submitted", "F24 submitted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records the quietanza and closes the ledger. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="receipt">The receipt.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("delegations/{id:guid}/quietanza", Name = "treasury.f24.quietanza")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Quietanza(Guid id, [FromForm(Name = "receipt")] IFormFile? receipt, [FromServices] IValidator<RegisterF24QuietanzaCommand> validator, CancellationToken cancellationToken)
    {
        var upload = await TreasuryFilingPayload.UploadAsync(receipt, cancellationToken).ConfigureAwait(false);
        var form = TreasuryFilingPayload.ToJson(await Request.ReadFormAsync(cancellationToken).ConfigureAwait(false));
        var command = await TreasuryFilingPayload.QuietanzaAsync(id, form, upload, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_settled", "F24 settled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the receipt of the quietanza.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("delegations/{id:guid}/quietanza/download", Name = "treasury.f24.quietanza.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DownloadQuietanza(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadF24QuietanzaQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), "application/octet-stream", file.FileName);
    }

    /// <summary>Records that the flow was refused. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("delegations/{id:guid}/reject", Name = "treasury.f24.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RejectF24Command> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryFilingPayload.RejectAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_rejected", "F24 rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Returns a rejected delegation to draft. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("delegations/{id:guid}/reopen", Name = "treasury.f24.reopen")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reopen(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReopenF24Command(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_reopened", "F24 reopened", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates or replaces a tax credit. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("tax-credits", Name = "treasury.f24.tax-credits.save")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveTaxCredit([FromBody] JsonElement body, [FromServices] IValidator<SaveF24TaxCreditCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryFilingPayload.TaxCreditAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.f24_tax_credit_saved", "Tax credit saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
