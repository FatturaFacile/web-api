// <copyright file="RegistrationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Security;
using FatturaFacile.Application.Iam.Registration;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Self-service registration of a company: it replaces the generic Identity "/register" endpoint (this route has the
/// lower order) and answers 404 unless the "Auth:AllowRegistration" setting is on.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
/// <param name="settings">The authentication settings.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
public sealed class RegistrationController(ISender mediator, ResourceMessages messages, IOptions<AuthSettings> settings) : ControllerBase
{
    /// <summary>
    /// Registers a company, its tenant and its owner.
    /// </summary>
    /// <param name="request">The registration data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>202 Accepted; a verification message is sent to the owner.</returns>
    [HttpPost("register", Name = "auth.register", Order = -1)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return RegisterCoreAsync(request, cancellationToken);
    }

    private async Task<IActionResult> RegisterCoreAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        if (!settings.Value.AllowRegistration)
        {
            return NotFound();
        }

        var command = new RegisterTenantCommand(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password,
            request.PasswordConfirmation,
            request.CompanyName,
            request.Country,
            request.TaxId,
            request.TermsAccepted,
            request.PrivacyAccepted);
        _ = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("iam.registration.registered", "Registration received. Check your e-mail to verify the address.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// The registration body.
    /// </summary>
    /// <param name="FirstName">The first name.</param>
    /// <param name="LastName">The last name.</param>
    /// <param name="Email">The e-mail address.</param>
    /// <param name="Password">The password.</param>
    /// <param name="PasswordConfirmation">The confirmation of the password.</param>
    /// <param name="CompanyName">The company name.</param>
    /// <param name="Country">The country of the company.</param>
    /// <param name="TaxId">The tax identifier.</param>
    /// <param name="TermsAccepted">Whether the terms were accepted.</param>
    /// <param name="PrivacyAccepted">Whether the privacy notice was accepted.</param>
    public readonly record struct RegisterRequest(
        string? FirstName,
        string? LastName,
        string? Email,
        string? Password,
        string? PasswordConfirmation,
        string? CompanyName,
        string? Country,
        string? TaxId,
        bool? TermsAccepted,
        bool? PrivacyAccepted);
}
