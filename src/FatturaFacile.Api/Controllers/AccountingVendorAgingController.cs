// <copyright file="AccountingVendorAgingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Payables;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The vendor aging of the mobile accounting API (Laravel "Api\V1\Accounting\VendorAgingController", module "ledger"). It needs the
/// read level of the module.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/accounting/vendor-aging")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AccountingVendorAgingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Reads the aging of the open supplier invoices as of "as_of_date" (today by default), optionally of one "supplier_id".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The aging buckets and the suppliers.</returns>
    [HttpGet(Name = "accounting.vendor-aging")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<PayablesAgingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var aging = await mediator.Send(AccountingLedgerRequest.ReadVendorAging(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("accounting.messages.vendor_aging_retrieved", "Vendor aging retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(aging, message));
    }
}
