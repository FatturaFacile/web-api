// <copyright file="ProcurementSupplierQualificationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The qualification of a supplier (Laravel "SupplierQualificationController", module "procurement"): the qualification
/// documents and the qualification status.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/suppliers/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementSupplierQualificationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the qualification documents of a supplier, the nearest expiry date first.
    /// </summary>
    /// <param name="id">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents.</returns>
    [HttpGet("documents", Name = "procurement.suppliers.documents.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SupplierDocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Documents(Guid id, CancellationToken cancellationToken)
    {
        var documents = await mediator.Send(new ListSupplierDocumentsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.supplier_documents_retrieved", "Supplier documents retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(documents, message));
    }

    /// <summary>
    /// Registers a qualification document of a supplier. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The supplier.</param>
    /// <param name="body">The document fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document.</returns>
    [HttpPost("documents", Name = "procurement.suppliers.documents.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreDocument(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddSupplierDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SupplierDocumentPayload.Parse(body).EnsureAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var document = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.supplier_document_created", "Supplier document created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(document, message));
    }

    /// <summary>
    /// Sets the qualification status of a supplier, with its review day and tolerances.
    /// </summary>
    /// <param name="id">The supplier.</param>
    /// <param name="body">The qualification fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The qualified supplier.</returns>
    [HttpPut("qualification", Name = "procurement.suppliers.qualification")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Qualification(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateSupplierQualificationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SupplierQualificationPayload.Parse(body).EnsureAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var supplier = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.supplier_qualification_updated", "Supplier qualification updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(supplier, message));
    }
}
