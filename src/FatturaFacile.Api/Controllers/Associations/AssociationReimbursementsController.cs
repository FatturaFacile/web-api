// <copyright file="AssociationReimbursementsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Associations.Reimbursements;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>Expense and mileage reimbursements with their proofs.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationReimbursementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Lists reimbursements (grid protocol).</summary>
    /// <param name="year">Only this year.</param>
    /// <param name="status">Only this status.</param>
    /// <param name="memberId">Only this person.</param>
    /// <param name="campaignId">Only this campaign.</param>
    /// <param name="projectId">Only this project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reimbursements.</returns>
    [HttpGet("reimbursements", Name = "associations.reimbursements.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ReimbursementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery] int? year, [FromQuery] string? status, [FromQuery(Name = "member_id")] Guid? memberId, [FromQuery(Name = "campaign_id")] Guid? campaignId, [FromQuery(Name = "project_id")] Guid? projectId, CancellationToken cancellationToken)
    {
        var query = new ListReimbursementsQuery(GridRequestReader.Read(Request.Query), year, status, memberId, campaignId, projectId);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.reimbursements_loaded", "Reimbursements retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Submits an expense or a journey with an own vehicle.</summary>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reimbursement.</returns>
    [HttpPost("reimbursements", Name = "associations.reimbursements.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReimbursementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store([FromBody] SubmitReimbursementCommand payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return StoreCoreAsync(payload, cancellationToken);
    }

    /// <summary>Attaches a receipt or another proof.</summary>
    /// <param name="id">The reimbursement.</param>
    /// <param name="file">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proof.</returns>
    [HttpPost("reimbursements/{id:guid}/attachments", Name = "associations.reimbursements.attachments.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    [ProducesResponseType<ApiResponse<ReimbursementAttachmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Attach(Guid id, IFormFile? file, CancellationToken cancellationToken)
    {
        ReadOnlyMemory<byte>? content = null;
        if (file is not null)
        {
            var buffer = new MemoryStream();
            await using (buffer.ConfigureAwait(false))
            {
                await file.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
                content = buffer.ToArray();
            }
        }

        var result = await mediator.Send(new AttachReimbursementProofCommand(id, file?.FileName, file?.ContentType, content), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.reimbursement_proof_attached", "Document attached", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Downloads a proof of a reimbursement.</summary>
    /// <param name="id">The proof.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("reimbursement-attachments/{id:guid}/download", Name = "associations.reimbursement-attachments.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DownloadReimbursementProofQuery(id), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    /// <summary>Approves or rejects a reimbursement.</summary>
    /// <param name="id">The reimbursement.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the decided reimbursement.</returns>
    [HttpPost("reimbursements/{id:guid}/decision", Name = "associations.reimbursements.decision")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReimbursementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Decide(Guid id, [FromBody] DecideReimbursementPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return DecideCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Pays an approved reimbursement and posts it to the general ledger.</summary>
    /// <param name="id">The reimbursement.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the paid reimbursement.</returns>
    [HttpPost("reimbursements/{id:guid}/pay", Name = "associations.reimbursements.pay")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReimbursementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Pay(Guid id, [FromBody] PayReimbursementPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return PayCoreAsync(id, payload, cancellationToken);
    }

    private async Task<IActionResult> StoreCoreAsync(SubmitReimbursementCommand payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(payload, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.reimbursement_submitted", "Reimbursement submitted", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> DecideCoreAsync(Guid id, DecideReimbursementPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DecideReimbursementCommand(id, payload.Approved, payload.Reason), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.reimbursement_decided", "Decision recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> PayCoreAsync(Guid id, PayReimbursementPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PayReimbursementCommand(id, payload.PaidOn, payload.PaymentMethod), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.reimbursement_paid", "Reimbursement paid", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
