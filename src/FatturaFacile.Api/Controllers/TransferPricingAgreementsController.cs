// <copyright file="TransferPricingAgreementsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.TransferPricing;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Intercompany agreements, their benefit test and signed contract (module "transfer_pricing").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(TransferPricingRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TransferPricingAgreementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the agreements; "status", "service_category", "recipient_tenant_id" and "q" filter them.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("agreements", Name = "transfer-pricing.agreements.index")]
    [ModuleAccess(TransferPricingRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AgreementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var list = new ListAgreementsQuery(
            GridRequestReader.Read(Request.Query),
            query.ReadText("status"),
            query.ReadText("service_category"),
            query.ReadGuid("recipient_tenant_id"),
            query.ReadText("q"));
        var result = await mediator.Send(list, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await MessageAsync("listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Registers an agreement. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("agreements", Name = "transfer-pricing.agreements.store")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AgreementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveAgreementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TransferPricingPayload.AgreementAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("agreement_saved", "The intercompany agreement was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>An agreement.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("agreements/{id:guid}", Name = "transfer-pricing.agreements.show")]
    [ModuleAccess(TransferPricingRoutes.Module)]
    [ProducesResponseType<ApiResponse<AgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAgreementQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes an agreement; a field that is not sent keeps its value.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("agreements/{id:guid}", Name = "transfer-pricing.agreements.update")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveAgreementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TransferPricingPayload.AgreementAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("agreement_saved", "The intercompany agreement was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes an agreement.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("agreements/{id:guid}", Name = "transfer-pricing.agreements.destroy")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteAgreementCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("agreement_deleted", "The intercompany agreement was deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Activates an agreement that recharges at least one shared cost center.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("agreements/{id:guid}/activate", Name = "transfer-pricing.agreements.activate")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ChangeAgreementStatusCommand(id, TransferPricingVocabulary.Active), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("agreement_activated", "The intercompany agreement is active.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Suspends an agreement.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("agreements/{id:guid}/suspend", Name = "transfer-pricing.agreements.suspend")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Suspend(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ChangeAgreementStatusCommand(id, TransferPricingVocabulary.Suspended), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("agreement_suspended", "The intercompany agreement was suspended.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records the benefit test evidence; the test is verified only with every point ticked.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("agreements/{id:guid}/benefit-test", Name = "transfer-pricing.agreements.benefit-test")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> BenefitTest(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordBenefitTestCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TransferPricingPayload.BenefitTestAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("benefit_test_saved", "The benefit test evidence was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Attaches the signed contract (multipart "file").</summary>
    /// <param name="id">The record.</param>
    /// <param name="upload">The uploaded file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("agreements/{id:guid}/attachment", Name = "transfer-pricing.agreements.attach")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<AgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Attach(Guid id, [FromForm(Name = "file")] IFormFile? upload, CancellationToken cancellationToken)
    {
        var file = await TransferPricingUploads.ReadAsync(upload, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new AttachAgreementContractCommand(id, file), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("attachment_saved", "The contract was attached.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the signed contract.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("agreements/{id:guid}/attachment", Name = "transfer-pricing.agreements.attachment")]
    [ModuleAccess(TransferPricingRoutes.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Attachment(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadAgreementContractQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("transferPricing.message." + key, fallback, cancellationToken);
}
