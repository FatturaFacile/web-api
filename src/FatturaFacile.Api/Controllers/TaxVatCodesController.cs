// <copyright file="TaxVatCodesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The VAT codes the accounts of the general ledger refer to.</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/tax/vat-codes")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TaxVatCodesController(ISender mediator) : ControllerBase
{
    /// <summary>Lists the usable VAT codes of the company, by code.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The codes.</returns>
    [HttpGet(Name = "tax.vat-codes.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<VatCodeOptionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListVatCodeOptionsQuery(), cancellationToken).ConfigureAwait(false)));
}
