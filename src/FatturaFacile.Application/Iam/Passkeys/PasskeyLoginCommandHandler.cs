// <copyright file="PasskeyLoginCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Runtime.CompilerServices;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Handles <see cref="PasskeyLoginCommand"/>: verifies the assertion, applies the account and tenant access rules and
/// audits the outcome. A passkey is a strong factor, so no second step follows.
/// </summary>
/// <param name="passkeys">The WebAuthn service.</param>
/// <param name="credentials">The credential repository.</param>
/// <param name="accounts">The account gateway.</param>
/// <param name="memberships">The tenant membership repository.</param>
/// <param name="policies">The tenant security policies.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PasskeyLoginCommandHandler(
    IPasskeyService passkeys,
    IRepository<WebAuthnCredential> credentials,
    IAccountGateway accounts,
    IRepository<TenantMembership> memberships,
    ISecurityPolicyProvider policies,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<PasskeyLoginCommand, PasskeyLoginResult>
{
    /// <summary>
    /// The authentication method recorded in the audit trail.
    /// </summary>
    public const string AuthMethod = "passkey";

    /// <summary>
    /// The code of the 403 answer when the account or the tenant cannot be opened.
    /// </summary>
    public const string DeniedCode = "passkey_login_denied";

    /// <summary>
    /// The code of the 403 answer when the tenant only accepts single sign-on.
    /// </summary>
    public const string SsoRequiredCode = "sso_required";

    /// <inheritdoc/>
    public Task<PasskeyLoginResult> Handle(PasskeyLoginCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Guid? RequireAccess(IReadOnlyList<TenantMembership> rows, AccountInfo account, Guid wanted) =>
        rows.Any(m => m.TenantId == wanted) || account.IsPlatformAdmin
            ? wanted
            : throw new ForbiddenAccessException(DeniedCode, "The account has no access to the requested tenant.");

    private static Guid? DefaultTenant(IReadOnlyList<TenantMembership> rows, AccountInfo account) =>
        rows.Count == 0 && !account.IsPlatformAdmin
            ? throw new ForbiddenAccessException(DeniedCode, "The account has no active tenant.")
            : account.PreferredTenantId ?? rows.Select(m => m.TenantId).FirstOrDefault();

    private async Task<PasskeyLoginResult> HandleCoreAsync(PasskeyLoginCommand request, CancellationToken cancellationToken)
    {
        var holder = new StrongBox<WebAuthnCredential?>();
        var assertion = await passkeys.FinishLoginAsync(
            request.CeremonyId!.Value,
            request.Credential,
            async (credentialId, token) =>
            {
                var rows = await credentials.ListAsync(c => c.CredentialId == credentialId && c.RevokedAt == null, token).ConfigureAwait(false);
                holder.Value = rows.Count > 0 ? rows[0] : null;
                return holder.Value is { } row ? new PasskeyStoredCredential(row.CredentialId, row.UserId, row.PublicKey, row.SignCount) : null;
            },
            cancellationToken).ConfigureAwait(false);
        var matched = holder.Value;
        if (assertion is null || matched is null)
        {
            await audit.RecordAsync(
                new SecurityAuditRecord { EventType = SecurityAuditEvents.PasskeyLogin, Success = false, SubjectUserId = matched?.UserId, AuthMethod = AuthMethod, Reason = "invalid_assertion" },
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw RequestValidationException.ForField("credential", "The passkey could not be verified.");
        }

        var account = await accounts.FindByIdAsync(matched.UserId, cancellationToken).ConfigureAwait(false);
        if (account is not { IsActive: true, EmailConfirmed: true })
        {
            throw new ForbiddenAccessException(DeniedCode, "This account cannot sign in.");
        }

        var tenantId = await ResolveTenantAsync(account, request.TenantId, cancellationToken).ConfigureAwait(false);
        if (tenantId is not null
            && !account.IsPlatformAdmin
            && (await policies.ForTenantAsync(tenantId, cancellationToken).ConfigureAwait(false)).SsoOnly)
        {
            throw new ForbiddenAccessException(SsoRequiredCode, "The tenant only accepts single sign-on.");
        }

        matched.RecordUse(clock.UtcNow, assertion.SignCount);
        credentials.Update(matched);
        await audit.RecordAsync(
            new SecurityAuditRecord { EventType = SecurityAuditEvents.PasskeyLogin, SubjectUserId = account.Id, TenantId = tenantId, AuthMethod = AuthMethod, MfaMethod = "webauthn" },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PasskeyLoginResult(account.Id, tenantId);
    }

    private async Task<Guid?> ResolveTenantAsync(AccountInfo account, Guid? requested, CancellationToken cancellationToken)
    {
        var rows = await memberships.ListAsync(m => m.UserId == account.Id && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        return requested is { } wanted ? RequireAccess(rows, account, wanted) : DefaultTenant(rows, account);
    }
}
