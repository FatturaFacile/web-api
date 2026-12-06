// <copyright file="SecurityPiiController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Iam.Pii;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Disclosure of masked personal data (module "audit_trail"); every disclosure is audited with its justification.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/security/pii")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SecurityPiiController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Reveals one masked field of one record.
    /// </summary>
    /// <param name="request">What to reveal and why.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The clear value.</returns>
    [HttpPost("unmask", Name = "security.pii.unmask")]
    [ModuleAccess(SecuritySettingsController.AuditModule)]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<UnmaskedPiiDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Unmask([FromBody] UnmaskRequest request, CancellationToken cancellationToken)
    {
        var value = await mediator.Send(new UnmaskPiiCommand(request.EntityType, request.EntityId, request.Field, request.Justification), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(value, await messages.TranslateAsync("iam.pii.unmasked", "Value revealed.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// The unmask body.
    /// </summary>
    /// <param name="EntityType">The kind of record.</param>
    /// <param name="EntityId">The record identifier.</param>
    /// <param name="Field">The field name.</param>
    /// <param name="Justification">Why the value is needed.</param>
    public readonly record struct UnmaskRequest(string? EntityType, string? EntityId, string? Field, string? Justification);
}
