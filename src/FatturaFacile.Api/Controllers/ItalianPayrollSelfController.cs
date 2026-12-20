// <copyright file="ItalianPayrollSelfController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ItalianPayroll;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ItalianPayroll;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The payslips of the employee of the caller. Every user with an employee record in the company can read them
/// (the "italian_payroll_self" module); an employee only reaches the payslips handed to the employee.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/italian-payroll/my-payslips")]
[Produces("application/json")]
public sealed class ItalianPayrollSelfController(ISender mediator, ResourceMessages messages) : PayrollResponseController(messages)
{
    private const string Module = "italian_payroll_self";

    /// <summary>Lists the payslips handed to the employee of the caller, the newest month first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "italian-payroll.my-payslips")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MyPayslipDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new ListMyPayslipsQuery(), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Opens a payslip (document_kind "cedolino") or an annual certification ("cu") of the caller as a PDF file and records who opened it
    /// (optionally with the biometric confirmation of the employee).
    /// </summary>
    /// <param name="distributionId">The distribution.</param>
    /// <param name="body">The request body: document_kind and biometric_confirmed.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpPost("{distributionId:guid}/open", Name = "italian-payroll.my-payslips.open")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Produces("application/pdf", "application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Open(Guid distributionId, [FromBody] JsonElement body, [FromServices] IValidator<OpenMyPayslipCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianPayrollPayload.OpenPayslipAsync(distributionId, body, HttpContext.Connection.RemoteIpAddress?.ToString(), Request.Headers.UserAgent.ToString(), validator, cancellationToken).ConfigureAwait(false);
        var file = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
