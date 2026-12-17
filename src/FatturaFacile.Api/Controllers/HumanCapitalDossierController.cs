// <copyright file="HumanCapitalDossierController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.HumanResources;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.HumanResources.Contracts;
using FatturaFacile.Application.HumanResources.CrossBorder;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Application.HumanResources.Employees;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Employee master data and digital dossier.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hcm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class HumanCapitalDossierController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";

    /// <summary>Lists the employee dossiers.</summary>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("employees", Name = "hcm.employees.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EmployeeDossierDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
        // An identifier that cannot be parsed matches nothing.
        Guid? Identifier(string key)
        {
            var raw = Text(key);
            var parsed = Guid.TryParse(raw, out var id) ? id : Guid.Empty;
            return raw is null ? null : parsed;
        }

        var query = new ListDossiersQuery(GridRequestReader.Read(Request.Query), Text("status"), Identifier("legal_entity_id"), Identifier("department_id"), Text("search"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("hr.message.dossiers", "Employee dossiers", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a dossier.</summary>
    /// <param name="body">body.</param>
    /// <param name="validator">validator.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("employees", Name = "hcm.employees.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EmployeeDossierDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateDossierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrDossierPayload.CreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.dossier_saved", "Dossier saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads a dossier.</summary>
    /// <param name="id">id.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("employees/{id:guid}", Name = "hcm.employees.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<EmployeeDossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDossierQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.dossier", "Employee dossier", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Updates a dossier.</summary>
    /// <param name="id">id.</param>
    /// <param name="body">body.</param>
    /// <param name="validator">validator.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPut("employees/{id:guid}", Name = "hcm.employees.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EmployeeDossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateDossierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrDossierPayload.UpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.dossier_saved", "Dossier saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Archives an employee.</summary>
    /// <param name="id">id.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpDelete("employees/{id:guid}", Name = "hcm.employees.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteEmployeeCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the dossier history.</summary>
    /// <param name="id">id.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("employees/{id:guid}/history", Name = "hcm.employees.history")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DossierHistoryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> History(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDossierHistoryQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.dossier_history", "Dossier history", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records a contract amendment.</summary>
    /// <param name="id">id.</param>
    /// <param name="body">body.</param>
    /// <param name="validator">validator.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("employees/{id:guid}/amendments", Name = "hcm.employees.amendments.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EmploymentContractDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Amend(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordAmendmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrDossierPayload.AmendmentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.amendment_recorded", "Amendment recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Lists the delivered documents.</summary>
    /// <param name="id">id.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("employees/{id:guid}/documents", Name = "hcm.employees.documents.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DocumentDeliveryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Documents(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDocumentDeliveriesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.documents", "Documents", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads the work permit profile.</summary>
    /// <param name="id">id.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("employees/{id:guid}/permit-profile", Name = "hcm.employees.permit-profile.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PermitProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PermitProfile(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPermitProfileQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.permit_profile", "Work permit profile", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves the work permit profile.</summary>
    /// <param name="id">id.</param>
    /// <param name="body">body.</param>
    /// <param name="validator">validator.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPut("employees/{id:guid}/permit-profile", Name = "hcm.employees.permit-profile.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PermitProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SavePermitProfile(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SavePermitProfileCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrDossierPayload.PermitAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.permit_profile_saved", "Work permit profile saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records remote work.</summary>
    /// <param name="id">id.</param>
    /// <param name="body">body.</param>
    /// <param name="validator">validator.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("employees/{id:guid}/remote-work-logs", Name = "hcm.employees.remote-work-logs.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RemoteWorkLogDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> LogRemoteWork(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddRemoteWorkLogCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrDossierPayload.RemoteWorkAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.remote_work_logged", "Remote work recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Summarises the remote work.</summary>
    /// <param name="id">id.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("employees/{id:guid}/remote-work-summary", Name = "hcm.employees.remote-work-summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RemoteWorkSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoteWorkSummary(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRemoteWorkSummaryQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.remote_work_summary", "Remote work summary", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Searches the border municipalities.</summary>
    /// <param name="search">Name or ISTAT code.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("reference/border-municipalities", Name = "hcm.reference.border-municipalities")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BorderMunicipalityDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> BorderMunicipalities([FromQuery] string? search, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBorderMunicipalitiesQuery(search), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.border_municipalities", "Border municipalities", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads the compliance alerts.</summary>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("dashboard/compliance-alerts", Name = "hcm.dashboard.compliance-alerts")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ComplianceAlertsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ComplianceAlerts(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetComplianceAlertsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.compliance_alerts", "Compliance alerts", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
