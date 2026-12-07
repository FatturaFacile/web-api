// <copyright file="LedgerUsTaxExemptionCertificatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The sales tax exemption certificates of the customers (Laravel "UsTaxExemptionCertificateController", module "ledger"). Every
/// call needs the owner, admin or accountant role of the tenant (403 otherwise); reads need the read level of the module, changes
/// the write level. Send an "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/us-tax/exemption-certificates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerUsTaxExemptionCertificatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the certificates, optionally of one "contact_id" or one "state".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The certificates.</returns>
    [HttpGet(Name = "general-ledger.us-tax.exemption-certificates.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<UsTaxExemptionCertificateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var contact = reader.ReadGuid("contact_id");
        var state = reader.ReadString("state");
        reader.ThrowIfInvalid();
        var rows = await mediator.Send(new ListUsTaxExemptionCertificatesQuery(contact, state), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows));
    }

    /// <summary>
    /// Creates a certificate.
    /// </summary>
    /// <param name="body">The certificate fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The certificate.</returns>
    [HttpPost(Name = "general-ledger.us-tax.exemption-certificates.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<UsTaxExemptionCertificateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveUsTaxExemptionCertificateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await UsTaxExemptionCertificatePayload.Parse(body).ToCommandAsync(id: null, validator, cancellationToken).ConfigureAwait(false);
        var certificate = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_tax_certificate_created", "Exemption certificate created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(certificate, message));
    }

    /// <summary>
    /// Updates the supplied fields of a certificate; its customer and state never change.
    /// </summary>
    /// <param name="id">The certificate identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The certificate.</returns>
    [HttpPut("{id:guid}", Name = "general-ledger.us-tax.exemption-certificates.update")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<UsTaxExemptionCertificateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveUsTaxExemptionCertificateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await UsTaxExemptionCertificatePayload.Parse(body).ToCommandAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var certificate = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_tax_certificate_updated", "Exemption certificate updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(certificate, message));
    }

    /// <summary>
    /// Deletes a certificate.
    /// </summary>
    /// <param name="id">The certificate identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "general-ledger.us-tax.exemption-certificates.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteUsTaxExemptionCertificateCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_tax_certificate_deleted", "Exemption certificate deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
