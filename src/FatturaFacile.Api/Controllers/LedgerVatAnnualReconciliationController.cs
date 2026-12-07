// <copyright file="LedgerVatAnnualReconciliationController.cs" company="Fattura Facile">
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

/// <summary>
/// The annual VAT reconciliation of the general ledger (Laravel "TaxSettlementController@annualReconciliation", module "ledger"). It
/// needs the read level of the module and accounting access.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/vat-annual-reconciliation")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerVatAnnualReconciliationController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Reconciles the settlements of a year ("year", the current year when missing) with the ledger.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciliation under "data".</returns>
    [HttpGet(Name = "general-ledger.vat-annual-reconciliation.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<VatAnnualReconciliationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var year = reader.ReadInt("year");
        reader.ThrowIfInvalid();
        var reconciliation = await mediator.Send(new GetVatAnnualReconciliationQuery(year), cancellationToken).ConfigureAwait(false);
        return Ok(new Dictionary<string, object?>(StringComparer.Ordinal) { ["data"] = reconciliation });
    }
}
