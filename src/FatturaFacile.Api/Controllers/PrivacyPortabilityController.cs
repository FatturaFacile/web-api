// <copyright file="PrivacyPortabilityController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Privacy.Compliance.Requests;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The portable dossier of a data subject (Laravel "PrivacyComplianceController::exportSubjectDossier", module "system").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/privacy/portability")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PrivacyPortabilityController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the privacy endpoints (owners and administrators).
    /// </summary>
    public const string Module = "system";

    /// <summary>
    /// Exports the machine-readable dossier of a contact or employee; the export is logged in the sensitive access log.
    /// </summary>
    /// <param name="subjectType">"contact" or "employee".</param>
    /// <param name="subjectId">The subject.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dossier.</returns>
    [HttpGet("{subjectType}/{subjectId:guid}", Name = "settings.privacy.portability.export")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SubjectDossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(string subjectType, Guid subjectId, CancellationToken cancellationToken)
    {
        var dossier = await mediator.Send(new ExportSubjectDossierCommand(subjectType, subjectId, HttpContext.Connection.RemoteIpAddress?.ToString()), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dossier, await messages.TranslateAsync("privacy.messages.retrieved", "Data retrieved successfully", cancellationToken).ConfigureAwait(false)));
    }
}
