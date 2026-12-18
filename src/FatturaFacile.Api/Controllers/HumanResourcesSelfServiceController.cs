// <copyright file="HumanResourcesSelfServiceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.HumanResources;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.HumanResources.ChangeRequests;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Application.HumanResources.SelfService;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Employee self-service: every member of the company reaches only the records of the employee linked to their user,
/// without access to the human resources module.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[Produces("application/json")]
[RequireTenantContext]
[Authorize]
public sealed class HumanResourcesSelfServiceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Reads the own employee record.</summary>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("hr/me", Name = "hr.me.profile")]
    [ProducesResponseType<ApiResponse<OwnProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Profile(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOwnProfileQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.employee", "Employee", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the own documents of the personnel file.</summary>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("hr/me/documents", Name = "hr.me.documents.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EmployeeDocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Documents(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListOwnDocumentsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.documents", "Documents", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads an own document of the personnel file.</summary>
    /// <param name="id">id.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <param name="inline">Show a PDF or image in the browser.</param>
    /// <returns>The file.</returns>
    [HttpGet("hr/me/documents/{id:guid}/download", Name = "hr.me.documents.download")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken, [FromQuery] bool inline = false)
    {
        var file = await mediator.Send(new DownloadOwnDocumentQuery(id), cancellationToken).ConfigureAwait(false);
        return this.HrFile(file, inline);
    }

    /// <summary>Reads the own dossier.</summary>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("hcm/me/dossier", Name = "hcm.me.dossier")]
    [ProducesResponseType<ApiResponse<EmployeeDossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Dossier(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOwnDossierQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.dossier", "Employee dossier", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the documents delivered to the current user.</summary>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("hcm/me/documents", Name = "hcm.me.documents")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DocumentDeliveryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Deliveries(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListOwnDeliveriesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.documents", "Documents", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Asks for a change to the own record. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">body.</param>
    /// <param name="validator">validator.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("hcm/me/change-requests", Name = "hcm.me.change-requests.store")]
    [ProducesResponseType<ApiResponse<ProfileChangeRequestDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RequestChange([FromBody] JsonElement body, [FromServices] IValidator<SubmitChangeRequestCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrPayslipPayload.SubmitAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.change_request_submitted", "Change request submitted", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
