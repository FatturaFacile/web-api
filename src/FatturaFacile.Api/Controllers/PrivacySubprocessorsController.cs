// <copyright file="PrivacySubprocessorsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Privacy.Compliance.Subprocessors;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The subprocessors of the company, with the Swiss nLPD adequacy check of their country (Laravel "PrivacyComplianceController", module "system").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/privacy/subprocessors")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PrivacySubprocessorsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the privacy endpoints (owners and administrators).
    /// </summary>
    public const string Module = "system";

    /// <summary>
    /// Lists the subprocessors, by name.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The subprocessors.</returns>
    [HttpGet("", Name = "settings.privacy.subprocessors.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PrivacySubprocessorDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var subprocessors = await mediator.Send(new ListPrivacySubprocessorsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(subprocessors, await messages.TranslateAsync("privacy.messages.retrieved", "Data retrieved successfully", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Registers a subprocessor. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The subprocessor fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The subprocessor.</returns>
    [HttpPost("", Name = "settings.privacy.subprocessors.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacySubprocessorDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreatePrivacySubprocessorCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePrivacySubprocessorCommand(
            reader.ReadString(body, "name").Value,
            reader.ReadString(body, "service_type").Value,
            reader.ReadString(body, "country_code").Value,
            reader.ReadString(body, "safeguard_mechanism").Value,
            reader.ReadDate(body, "dpa_signed_at").Value,
            reader.ReadBoolean(body, "is_active").Value);
        var subprocessor = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(subprocessor, await messages.TranslateAsync("privacy.messages.subprocessor_registered", "Subprocessor registered with Swiss nLPD Art. 16 cross-border adequacy check", cancellationToken).ConfigureAwait(false)));
    }
}
