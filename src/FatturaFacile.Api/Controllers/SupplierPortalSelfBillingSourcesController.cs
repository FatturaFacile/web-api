// <copyright file="SupplierPortalSelfBillingSourcesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Application.SupplierPortals.SelfBilling;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>What the active agreements can bill.</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-portal/self-billing/sources")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierPortalSelfBillingSourcesController(ISender mediator) : ControllerBase
{
    /// <summary>The unbilled sources of a supplier or of an agreement, in a period.</summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "supplier-portal.self-billing.sources")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "agreement_id")] Guid? agreementId,
        [FromQuery(Name = "supplier_id")] Guid? supplierId,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListSelfBillingSourcesQuery(agreementId, supplierId, from, to), cancellationToken).ConfigureAwait(false)));
}
