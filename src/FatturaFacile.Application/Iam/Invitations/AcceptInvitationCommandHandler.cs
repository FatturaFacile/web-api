// <copyright file="AcceptInvitationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Governance;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Passwords;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Invitations;

/// <summary>
/// Handles <see cref="AcceptInvitationCommand"/>: creates the account of a new invitee (password checked against the
/// policy of the inviting tenant) or requires the existing invitee to be signed in, adds the tenant membership with the
/// invited role and closes the invitation.
/// </summary>
/// <param name="lookup">The invitation lookup.</param>
/// <param name="currentUser">The current user (anonymous for a new invitee).</param>
/// <param name="policies">The security policy provider.</param>
/// <param name="accounts">The invitation account gateway.</param>
/// <param name="invitations">The invitation repository.</param>
/// <param name="memberships">The membership repository.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="segregation">The segregation of duties rules.</param>
public sealed class AcceptInvitationCommandHandler(
    InvitationLookup lookup,
    ICurrentUserService currentUser,
    ISecurityPolicyProvider policies,
    IInvitationAccountGateway accounts,
    IRepository<TenantInvitation> invitations,
    IRepository<TenantMembership> memberships,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    GovernanceSod segregation) : IRequestHandler<AcceptInvitationCommand, InvitationAcceptedDto>
{
    /// <summary>
    /// The error code of an existing invitee who is not signed in with the invited account.
    /// </summary>
    public const string SignInRequiredCode = "invitation_sign_in_required";

    /// <summary>
    /// The error code of an invitee who already belongs to the tenant.
    /// </summary>
    public const string AlreadyMemberCode = "invitation_already_member";

    /// <inheritdoc/>
    public Task<InvitationAcceptedDto> Handle(AcceptInvitationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvitationAcceptedDto> HandleCoreAsync(AcceptInvitationCommand request, CancellationToken cancellationToken)
    {
        var found = await lookup.RequirePendingAsync(request.Token!, cancellationToken).ConfigureAwait(false);
        var invitation = found.Invitation;
        var tenantId = found.Tenant.Id;
        Guid userId;
        var created = found.Account is null;
        if (found.Account is { } existing)
        {
            userId = currentUser.UserId == existing.Id
                ? existing.Id
                : throw new ForbiddenAccessException(SignInRequiredCode, "Sign in with the invited account to accept this invitation.");
            if (await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false))
            {
                throw new BusinessRuleViolationException(AlreadyMemberCode, "The account already belongs to this tenant.");
            }

            await accounts.AdoptTenantIfNoneAsync(userId, tenantId, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            userId = await CreateAccountAsync(request, invitation.Email, tenantId, cancellationToken).ConfigureAwait(false);
        }

        await segregation.ReviewAssignmentAsync(tenantId, userId, invitation.Role, [.. invitation.Modules], cancellationToken).ConfigureAwait(false);
        var membership = new TenantMembership(tenantId, userId, invitation.Role);
        membership.ReplacePermissions(invitation.Modules);
        await memberships.AddAsync(membership, cancellationToken).ConfigureAwait(false);
        invitation.Accept(clock.UtcNow);
        invitations.Update(invitation);
        await audit.RecordAsync(
            new SecurityAuditRecord { EventType = SecurityAuditEvents.InvitationAccepted, SubjectUserId = userId, TenantId = tenantId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new InvitationAcceptedDto(tenantId, userId, invitation.Role, created);
    }

    private async Task<Guid> CreateAccountAsync(AcceptInvitationCommand request, string email, Guid tenantId, CancellationToken cancellationToken)
    {
        List<KeyValuePair<string, IReadOnlyList<string>>> errors = [];
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors.Add(new("name", ["The name field is required to create the account."]));
        }

        if (string.IsNullOrEmpty(request.Password))
        {
            errors.Add(new("password", ["The password field is required to create the account."]));
        }
        else
        {
            var policy = await policies.ForTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);
            if (!PasswordPolicyEvaluator.Evaluate(request.Password, policy).Valid)
            {
                errors.Add(new("password", ["The password does not satisfy the security rules of the tenant."]));
            }
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors.ToDictionary(e => e.Key, e => e.Value, StringComparer.Ordinal));
        }

        var result = await accounts.CreateAsync(new NewAccountRequest(email, request.Name!.Trim(), FirstName: null, LastName: null, request.Password!, tenantId, EmailConfirmed: true), cancellationToken).ConfigureAwait(false);
        return result.UserId ?? throw RequestValidationException.ForField("password", result.Errors.Count > 0 ? result.Errors[0] : "The account could not be created.");
    }
}
