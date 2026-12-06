// <copyright file="ContactFiscalController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Fiscal;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Fiscal identifier checks of the contacts (Laravel "ContactFiscalController", module "crm").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContactFiscalController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = ContactsController.Module;

    /// <summary>
    /// Verifies the fiscal identifier of a contact and stamps the verification on it. Only Italian and Swiss
    /// contacts can be verified. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verification outcome.</returns>
    [HttpPost("contacts/{id:guid}/fiscal/verify", Name = "crm.contacts.fiscal.verify")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContactFiscalVerificationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Verify(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VerifyContactFiscalCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("crm.messages.fiscal_verified", "Fiscal data verified", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Looks a fiscal identifier up without a contact ("country" IT or CH, "vat_number" or "uid_number").
    /// </summary>
    /// <param name="body">The lookup fields.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lookup outcome.</returns>
    [HttpPost("fiscal/lookup", Name = "crm.fiscal.lookup")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FiscalLookupResult>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Lookup([FromBody] JsonElement body, [FromServices] IValidator<FiscalLookupQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new FiscalLookupQuery(
            reader.ReadString(body, "country").Value,
            reader.ReadString(body, "vat_number").Value,
            reader.ReadString(body, "uid_number").Value);
        var result = await mediator.Send(await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("crm.messages.fiscal_lookup", "Fiscal lookup completed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
