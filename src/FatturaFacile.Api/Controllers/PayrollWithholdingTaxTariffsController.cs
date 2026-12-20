// <copyright file="PayrollWithholdingTaxTariffsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PayrollManagement;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The cantonal withholding tax tariffs: a summary by canton and date, and the import of the tariff file of the federal tax administration.
/// Reading needs "payroll.read" and importing needs "payroll.write". Send an "Idempotency-Key" header to make the retries of a write safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/payroll/withholding-tax-tariffs")]
[Produces("application/json")]
public sealed class PayrollWithholdingTaxTariffsController(ISender mediator, ResourceMessages messages) : PayrollResponseController(messages)
{
    private const string Module = "payroll";

    /// <summary>Summarises the tariffs of the company by canton and validity date.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "payroll.withholding-tax-tariffs.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PayrollTariffSummaryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new ListWithholdingTaxTariffsQuery(), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Imports a tariff file. Send it as the "file" field of a multipart form, or as the "content" field of a form or of a JSON body.
    /// The rows of the cantons and dates of the file replace the ones imported before.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("import", Name = "payroll.withholding-tax-tariffs.import")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("application/json", "multipart/form-data", "application/x-www-form-urlencoded")]
    [ProducesResponseType<ApiResponse<PayrollTariffImportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Import(CancellationToken cancellationToken)
    {
        var content = await PayrollComplianceDocumentsPayload.ReadTariffContentAsync(Request, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(new ImportWithholdingTaxTariffsCommand(content), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }
}
