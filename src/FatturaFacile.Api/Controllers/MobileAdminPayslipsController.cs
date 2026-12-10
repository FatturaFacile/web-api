// <copyright file="MobileAdminPayslipsController.cs" company="Fattura Facile">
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
/// HR: the publication of payslips and tax documents to the document drawer of the employees.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/mobile/admin/payslips")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MobileAdminPayslipsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Uploads a PDF to the document drawer of an employee and notifies them by push. Multipart form: "user_id", "document_type"
    /// (payslip, cu, lohnausweis), "period_year", "period_month", "title", "country" (IT, CH) and the "file" (PDF, 10 MB at most).
    /// </summary>
    /// <param name="form">The form fields.</param>
    /// <param name="file">The PDF.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The published document.</returns>
    [HttpPost(Name = "mobile.admin.payslips.store")]
    [ModuleAccess(MobileModule.PayslipsAdmin, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayslipDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(IFormCollection form, IFormFile? file, [FromServices] IValidator<PublishPayslipCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MobilePayload.PublishPayslipAsync(form, file, validator, cancellationToken).ConfigureAwait(false);
        var document = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.document_published", "Document published", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(document, message));
    }
}
