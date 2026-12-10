// <copyright file="MobilePayslipsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Mobile;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Payslips;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The document drawer of the employee: payslips (LUL), Italian CU and Swiss Lohnausweis, with the read receipts.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/mobile/payslips")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MobilePayslipsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the published documents of the signed-in user, the newest period first. Filter with "type" and "year"; page with "page"
    /// and "per_page" (50 by default, 200 at most).
    /// </summary>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents of the page, with "current_page", "last_page" and "total" in the meta.</returns>
    [HttpGet(Name = "mobile.payslips.index")]
    [ModuleAccess(MobileModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PayslipDocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromServices] IValidator<ListPayslipsQuery> validator, CancellationToken cancellationToken)
    {
        var query = await MobileReadPayload.ListPayslipsAsync(Request.Query, validator, cancellationToken).ConfigureAwait(false);
        var page = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["current_page"] = query.Page,
            ["last_page"] = Math.Max(1, (int)Math.Ceiling(page.Total / (double)query.PerPage)),
            ["total"] = page.Total,
        };
        var message = await messages.TranslateAsync("mobile.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<IReadOnlyList<PayslipDocumentDto>>(page.Items, message, meta));
    }

    /// <summary>Streams the PDF of an own published document and records the read receipt on the first opening.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("{id:guid}/download", Name = "mobile.payslips.download")]
    [ModuleAccess(MobileModule.Name)]
    [Produces("application/pdf", "application/json")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadPayslipCommand(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), "application/pdf", file.FileName);
    }

    /// <summary>Records the read receipt of a document opened from a copy the app holds offline; only the first receipt is stored.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document and the instant it was first read.</returns>
    [HttpPost("{id:guid}/read-receipt", Name = "mobile.payslips.read-receipt")]
    [ModuleAccess(MobileModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReadReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReadReceipt(Guid id, CancellationToken cancellationToken)
    {
        var receipt = await mediator.Send(new RecordReadReceiptCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.read_receipt_recorded", "Read receipt recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }
}
