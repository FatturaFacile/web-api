// <copyright file="AssociationAccessVerifyController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Associations.Access;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>
/// Real-time credential verification endpoint called by QR and badge readers.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/association-access/verify")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class AssociationAccessVerifyController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Verifies a QR code or badge and returns allow or deny with a reason code.
    /// </summary>
    /// <param name="deviceKey">The X-Device-Key header.</param>
    /// <param name="deviceSecret">The X-Device-Secret header.</param>
    /// <param name="payload">The verification payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The access verification decision and occupancy count.</returns>
    [HttpPost("", Name = "associations.access.verify")]
    [ProducesResponseType<ApiResponse<VerifyAccessResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public Task<IActionResult> Verify(
        [FromHeader(Name = "X-Device-Key")] string? deviceKey,
        [FromHeader(Name = "X-Device-Secret")] string? deviceSecret,
        [FromBody] VerifyAssociationAccessPayload payload,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return VerifyCoreAsync(deviceKey, deviceSecret, payload, cancellationToken);
    }

    private async Task<IActionResult> VerifyCoreAsync(
        string? deviceKey,
        string? deviceSecret,
        VerifyAssociationAccessPayload payload,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new VerifyAccessCommand(deviceKey, deviceSecret, payload.Credential, payload.Direction),
            cancellationToken).ConfigureAwait(false);

        var message = await messages.TranslateAsync("associations.messages.access_verified", "Access verified", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
