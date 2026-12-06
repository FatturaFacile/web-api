// <copyright file="SecuritySettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Security;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Policies;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The security settings of the active tenant: policy, second factor requirement, MFA report, posture score and security
/// audit trail (module "system", posture and audit trail under "audit_trail").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SecuritySettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the security settings.
    /// </summary>
    public const string Module = "system";

    /// <summary>
    /// The module guarding the audit trail and the posture score.
    /// </summary>
    public const string AuditModule = "audit_trail";

    /// <summary>
    /// Gets the security policy.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    [HttpGet("settings/security/policy", Name = "settings.security.policy.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SecurityPolicyDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowPolicy(CancellationToken cancellationToken)
    {
        var policy = await mediator.Send(new GetSecurityPolicyQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, await Text("iam.security.policy_retrieved", "Security policy retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Updates the security policy; absent fields are kept. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The sections to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    [HttpPut("settings/security/policy", Name = "settings.security.policy.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SecurityPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdatePolicy([FromBody] JsonElement body, [FromServices] IValidator<UpdateSecurityPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = SecurityPolicyPayload.Read(body, reader);
        var policy = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, await Text("iam.security.policy_updated", "Security policy updated successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Gets the second factor requirement.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requirement.</returns>
    [HttpGet("settings/security/two-factor", Name = "settings.security.two-factor.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TwoFactorPolicyDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowTwoFactor(CancellationToken cancellationToken)
    {
        var policy = await mediator.Send(new GetTwoFactorPolicyQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, await Text("iam.security.policy_retrieved", "Security policy retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Requires (or stops requiring) a second factor from every member.
    /// </summary>
    /// <param name="body">The "require_two_factor" flag.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requirement.</returns>
    [HttpPut("settings/security/two-factor", Name = "settings.security.two-factor.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TwoFactorPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateTwoFactor([FromBody] JsonElement body, [FromServices] IValidator<UpdateTwoFactorPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateTwoFactorPolicyCommand(reader.ReadBoolean(body, "require_two_factor").Value);
        var policy = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, await Text("iam.security.policy_updated", "Security policy updated successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Resets the second factor of a member of the tenant (the member enrols again).
    /// </summary>
    /// <param name="userId">The member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpPost("settings/users/{userId:guid}/two-factor/reset", Name = "settings.users.two-factor.reset")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResetMemberTwoFactor(Guid userId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new ResetMemberTwoFactorCommand(userId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, await Text("iam.security.two_factor_reset", "The second factor of the member was reset.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Reports which members of the tenant enrolled a second factor.
    /// </summary>
    /// <param name="status">"enrolled" or "not_enrolled".</param>
    /// <param name="role">The role to keep.</param>
    /// <param name="search">Text looked for in the name and e-mail.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size, 5 to 100.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpGet("settings/security/mfa-report", Name = "settings.security.mfa-report")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MfaReportResult>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MfaReport(
        [FromQuery] string? status,
        [FromQuery] string? role,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery(Name = "per_page")] int perPage = 25,
        CancellationToken cancellationToken = default)
    {
        var report = await mediator.Send(new GetMfaReportQuery(status, role, search, page, perPage), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report, await Text("iam.security.mfa_report_retrieved", "MFA report retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Scores the security posture of the tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The score, grade and checks.</returns>
    [HttpGet("settings/security/posture", Name = "settings.security.posture")]
    [HttpGet("security/posture", Name = "security.posture")]
    [ModuleAccess(AuditModule)]
    [ProducesResponseType<ApiResponse<SecurityPostureDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Posture(CancellationToken cancellationToken)
    {
        var posture = await mediator.Send(new GetSecurityPostureQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(posture, await Text("iam.security.posture_retrieved", "Security posture retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Lists the security audit trail of the tenant, newest first.
    /// </summary>
    /// <param name="request">The filters and paging.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of events.</returns>
    [HttpGet("settings/security/audit", Name = "settings.security.audit.index")]
    [ModuleAccess(AuditModule)]
    [ProducesResponseType<ApiResponse<SecurityAuditPage>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Audit([FromQuery] SecurityAuditRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return AuditAsync(request.ToQuery(), cancellationToken);
    }

    /// <summary>
    /// Lists the event types of the security audit trail with their category.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The event types.</returns>
    [HttpGet("settings/security/audit/event-types", Name = "settings.security.audit.event-types")]
    [ModuleAccess(AuditModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SecurityAuditEventTypeDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> AuditEventTypes(CancellationToken cancellationToken)
    {
        var types = await mediator.Send(new ListSecurityAuditEventTypesQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(types, await Text("iam.security.audit_retrieved", "Security audit retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    private async Task<IActionResult> AuditAsync(ListSecurityAuditQuery query, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await Text("iam.security.audit_retrieved", "Security audit retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> Text(string key, string fallback, CancellationToken cancellationToken) => messages.TranslateAsync(key, fallback, cancellationToken);
}
