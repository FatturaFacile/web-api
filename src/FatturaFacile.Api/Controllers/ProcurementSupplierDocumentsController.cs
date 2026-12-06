// <copyright file="ProcurementSupplierDocumentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The supplier documents and the expiry of the qualifications of the procurement module (Laravel
/// "SupplierQualificationController"): the expiring documents, the deletion of a document and the expiry run.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementSupplierDocumentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the qualification documents that expire within "days" days (30 by default, 0 to 365) or already expired, the
    /// earliest expiry first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents.</returns>
    [HttpGet("supplier-documents/expiring", Name = "procurement.supplier-documents.expiring")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SupplierDocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Expiring(CancellationToken cancellationToken)
    {
        var documents = await mediator.Send(ProcurementInsightsHttp.ReadExpiringDocuments(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.supplier_documents_expiring_retrieved", "Expiring supplier documents retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(documents, message));
    }

    /// <summary>
    /// Deletes a qualification document (the record is kept as deleted). Answers 204 without a body.
    /// </summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("supplier-documents/{id:guid}", Name = "procurement.supplier-documents.destroy")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSupplierDocumentCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>
    /// Expires the qualification of every supplier that may order but has a mandatory document that has run out. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of suppliers that expired.</returns>
    [HttpPost("supplier-qualifications/expire", Name = "procurement.supplier-qualifications.expire")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpiredQualificationsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Expire(CancellationToken cancellationToken)
    {
        var expired = await mediator.Send(new ExpireSupplierQualificationsCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.supplier_qualifications_expired", "Supplier qualifications expired successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(expired, message));
    }
}
