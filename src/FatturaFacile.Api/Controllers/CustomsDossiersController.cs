// <copyright file="CustomsDossiersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Customs;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The forwarding dossiers (Laravel "DossierController", module "customs").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/customs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomsDossiersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CustomsSettingsController.Module;

    /// <summary>Lists the dossiers, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dossiers", Name = "customs.dossiers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomsDossierDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListCustomsDossiersQuery(query.ReadText("status"), query.ReadGuid("customer_contact_id"), GridRequestReader.Read(Request.Query));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "customs.message.dossiers_listed", "Dossiers retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Opens a dossier. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dossiers", Name = "customs.dossiers.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsDossierDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveCustomsDossierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsDossierPayload.DossierAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.dossier_opened", "Dossier opened.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Sums up the dossiers a customer opened in a month.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dossiers/monthly-summary", Name = "customs.dossiers.monthly-summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomsMonthlySummaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> MonthlySummary(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new GetCustomsDossierMonthlySummaryQuery(query.ReadGuid("contact_id"), query.ReadInt("year"), query.ReadInt("month"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.monthly_summary_loaded", "Monthly summary retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows a dossier with its charges, files, deliveries and declarations.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dossiers/{id:guid}", Name = "customs.dossiers.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomsDossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomsDossierQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.dossier_loaded", "Dossier retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a dossier; only the fields sent change.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("dossiers/{id:guid}", Name = "customs.dossiers.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsDossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveCustomsDossierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsDossierPayload.DossierAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.dossier_updated", "Dossier updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Checks that the duty and VAT billed are those assessed.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dossiers/{id:guid}/assessment-check", Name = "customs.dossiers.assessment-check")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomsBillingCheckDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssessmentCheck(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomsDossierAssessmentCheckQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.assessment_checked", "Assessment check completed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adds a cost or a revenue. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dossiers/{id:guid}/charges", Name = "customs.dossiers.charges.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsDossierChargeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddCharge(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddCustomsDossierChargeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsDossierPayload.ChargeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.charge_added", "Charge added.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Records a delivery. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dossiers/{id:guid}/deliveries", Name = "customs.dossiers.deliveries.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsDossierDeliveryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddDelivery(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddCustomsDossierDeliveryCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsDossierPayload.DeliveryAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.delivery_added", "Delivery recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Attaches a file (multipart fields "file" and "document_kind").</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="file">The file.</param>
    /// <param name="documentKind">invoice, delivery_note, loading_list, email or other.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dossiers/{id:guid}/documents", Name = "customs.dossiers.documents.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(StoreCustomsDossierDocumentCommand.MaxBytes + 1_048_576)]
    [ProducesResponseType<ApiResponse<CustomsDossierDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [SuppressMessage("Security", "S5693:Limit the content length of HTTP requests", Justification = "Dossier documents of up to 20 MiB are accepted; the request stays limited just above that.")]
    public async Task<IActionResult> StoreDocument(Guid id, IFormFile? file, [FromForm(Name = "document_kind")] string? documentKind, CancellationToken cancellationToken)
    {
        var content = file is null ? [] : await ReadAsync(file, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new StoreCustomsDossierDocumentCommand(id, file?.FileName, content, documentKind), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.document_attached", "Document attached.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Brings the assessed duty and import VAT into the dossier.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dossiers/{id:guid}/import-assessments", Name = "customs.dossiers.import-assessments")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomsDossierChargeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ImportAssessments(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ImportCustomsDossierAssessmentsCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.assessments_imported", "Assessment decisions imported.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Bills the open revenue of a dossier. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dossiers/{id:guid}/invoice", Name = "customs.dossiers.invoice")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsDossierInvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Invoice(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<InvoiceCustomsDossierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsDossierPayload.InvoiceAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.dossier_invoiced", "Dossier invoiced.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gets revenue, costs and margin; only for finance and the customs desk.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dossiers/{id:guid}/profitability", Name = "customs.dossiers.profitability")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ApiResponse<CustomsDossierProfitabilityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Profitability(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomsDossierProfitabilityQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.profitability_loaded", "Profitability retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private static async Task<byte[]> ReadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        // One byte more than the limit is enough for the validator to refuse the file.
        var buffer = new byte[(int)Math.Min(file.Length, StoreCustomsDossierDocumentCommand.MaxBytes + 1L)];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return buffer;
    }
}
