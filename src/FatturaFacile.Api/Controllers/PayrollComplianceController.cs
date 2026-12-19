// <copyright file="PayrollComplianceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PayrollManagement;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The child allowance overview and the compliance checks of the payroll module: Swiss permit alerts and the yearly salary declaration.
/// The salary declaration layout belongs to this application: it is not the certified Swissdec schema. Needs "payroll.read".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/payroll")]
[Produces("application/json")]
public sealed class PayrollComplianceController(ISender mediator, ResourceMessages messages) : PayrollResponseController(messages)
{
    private const string Module = "payroll";

    /// <summary>Reads the child allowances of the employees for a month (year and month are required, employee_id narrows the list).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("children/allowances", Name = "payroll.children.allowances")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ChildAllowanceOverviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ChildAllowances(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new GetChildAllowanceOverviewQuery(reader.ReadInt("year"), reader.ReadInt("month"), reader.ReadGuid("employee_id"));
        return await LoadedAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the Swiss permits that have expired or end inside the warning window (as_of, warning_days between 1 and 365, 90 by default).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("compliance/permit-alerts", Name = "payroll.compliance.permit-alerts")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PermitAlertsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PermitAlerts(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new GetPermitAlertsQuery(reader.ReadDate("as_of"), reader.ReadInt("warning_days"));
        return await LoadedAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Checks a salary declaration: the XML that is sent, or the one built for the year when none is sent.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The request validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("compliance/salary-declaration/validate", Name = "payroll.compliance.salary-declaration.validate")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SalaryDeclarationValidationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ValidateSalaryDeclaration([FromBody] JsonElement body, [FromServices] IValidator<ValidateSalaryDeclarationQuery> validator, CancellationToken cancellationToken)
    {
        var query = await PayrollAgreementPayload.SalaryDeclarationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await LoadedAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Downloads the yearly salary declaration as an XML file (year is required, version is 5.0 or 6.0).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The XML file.</returns>
    [HttpGet("compliance/salary-declaration/xml", Name = "payroll.compliance.salary-declaration.xml")]
    [ModuleAccess(Module)]
    [Produces("application/xml")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SalaryDeclarationXml(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new GetSalaryDeclarationXmlQuery(reader.ReadInt("year"), reader.ReadText("version"));
        var file = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
