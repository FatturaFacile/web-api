// <copyright file="LedgerVatCodePacksController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The VAT code packs of the general ledger (Laravel "LocalizationPackController", module "ledger"). Both calls need accounting
/// access; the import needs the write level of the module. Send an "Idempotency-Key" header to make retries of the import safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/vat-code-packs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerVatCodePacksController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Lists the packs and how many of their codes the tenant has.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The packs under "data".</returns>
    [HttpGet(Name = "general-ledger.vat-code-packs.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<VatCodePackDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var packs = await mediator.Send(new ListVatCodePacksQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(new Dictionary<string, object?>(StringComparer.Ordinal) { ["data"] = packs });
    }

    /// <summary>
    /// Imports the VAT codes of a country, leaving the codes the tenant has already.
    /// </summary>
    /// <param name="country">The ISO country code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The import result under "data".</returns>
    [HttpPost("{country}/import", Name = "general-ledger.vat-code-packs.import")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VatCodePackImportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Import(string country, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ImportVatCodePackCommand(country), cancellationToken).ConfigureAwait(false);
        return Ok(new Dictionary<string, object?>(StringComparer.Ordinal) { ["data"] = result });
    }
}
