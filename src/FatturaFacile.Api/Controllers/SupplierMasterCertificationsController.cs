// <copyright file="SupplierMasterCertificationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The certificate vault and the qualification onboarding of suppliers (module "procurement").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SupplierMasterRoute.Base)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierMasterCertificationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the certificates with the validity matrix.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("suppliers/{id:guid}/certifications", Name = "supplier-master.certifications.index")]
    [ModuleAccess(SupplierMasterRoute.Module)]
    [ProducesResponseType<CertificationVaultDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> CertificationsIndex(Guid id, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new GetSupplierCertificationsQuery(id), cancellationToken).ConfigureAwait(false));

    /// <summary>Adds a certificate.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("suppliers/{id:guid}/certifications", Name = "supplier-master.certifications.store")]
    [ModuleAccess(SupplierMasterRoute.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierCertificationDto>>(StatusCodes.Status201Created)]
    public async Task<IActionResult> CertificationsStore(Guid id, [FromBody] CertificationInput body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AddCertificationCommand(id, body), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Updates a certificate.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("certifications/{id:guid}", Name = "supplier-master.certifications.update")]
    [ModuleAccess(SupplierMasterRoute.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierCertificationDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> CertificationsUpdate(Guid id, [FromBody] CertificationInput body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateCertificationCommand(id, body), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records the verification of a certificate.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("certifications/{id:guid}/verify", Name = "supplier-master.certifications.verify")]
    [ModuleAccess(SupplierMasterRoute.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierCertificationDto>>(StatusCodes.Status200OK)]
    public Task<IActionResult> CertificationsVerify(Guid id, [FromBody] VerifyCertificationCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return CertificationsVerifyCoreAsync(id, body, cancellationToken);
    }

    /// <summary>Removes a certificate.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("certifications/{id:guid}", Name = "supplier-master.certifications.destroy")]
    [ModuleAccess(SupplierMasterRoute.Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> CertificationsDestroy(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new RemoveCertificationCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Shows the newest onboarding.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("suppliers/{id:guid}/onboarding", Name = "supplier-master.onboarding.show")]
    [ModuleAccess(SupplierMasterRoute.Module)]
    public async Task<IActionResult> OnboardingShow(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOnboardingQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.loaded", "Data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Starts an onboarding.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("suppliers/{id:guid}/onboarding", Name = "supplier-master.onboarding.start")]
    [ModuleAccess(SupplierMasterRoute.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OnboardingDto>>(StatusCodes.Status201Created)]
    public async Task<IActionResult> OnboardingStart(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new StartOnboardingCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Saves questionnaire answers.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("onboardings/{id:guid}/answers", Name = "supplier-master.onboarding.answers")]
    [ModuleAccess(SupplierMasterRoute.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OnboardingDto>>(StatusCodes.Status200OK)]
    public Task<IActionResult> OnboardingAnswers(Guid id, [FromBody] SaveOnboardingAnswersCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return OnboardingAnswersCoreAsync(id, body, cancellationToken);
    }

    /// <summary>Submits an onboarding.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("onboardings/{id:guid}/submit", Name = "supplier-master.onboarding.submit")]
    [ModuleAccess(SupplierMasterRoute.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OnboardingDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> OnboardingSubmit(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SubmitOnboardingCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Approves or rejects an onboarding.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("onboardings/{id:guid}/decision", Name = "supplier-master.onboarding.decide")]
    [ModuleAccess(SupplierMasterRoute.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OnboardingDto>>(StatusCodes.Status200OK)]
    public Task<IActionResult> OnboardingDecide(Guid id, [FromBody] DecideOnboardingCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return OnboardingDecideCoreAsync(id, body, cancellationToken);
    }

    private async Task<IActionResult> CertificationsVerifyCoreAsync(Guid id, VerifyCertificationCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body with { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> OnboardingAnswersCoreAsync(Guid id, SaveOnboardingAnswersCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body with { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> OnboardingDecideCoreAsync(Guid id, DecideOnboardingCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body with { Id = id, IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(), UserAgent = Request.Headers.UserAgent.ToString() }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
