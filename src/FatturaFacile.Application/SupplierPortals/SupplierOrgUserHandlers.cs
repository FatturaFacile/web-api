// <copyright file="SupplierOrgUserHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The users of a supplier, managed by its own owners and administrators.</summary>
/// <param name="sessions">The sessions.</param>
/// <param name="users">The portal users.</param>
/// <param name="accessLinks">Mails the invitation.</param>
/// <param name="activity">The activity recorder.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SupplierOrgUserHandlers(
    SupplierPortalSessions sessions,
    IRepository<SupplierPortalUser> users,
    SupplierPortalAccessLinks accessLinks,
    SupplierActivityRecorder activity,
    TimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ListOrgUsersQuery, IReadOnlyList<PortalUserDto>>,
      IRequestHandler<InviteOrgUserCommand, PortalUserDto>,
      IRequestHandler<UpdateOrgUserCommand, PortalUserDto>,
      IRequestHandler<ChangeOrgUserStatusCommand, PortalUserDto>
{
    private const string AdminRole = "ADMIN";

    /// <inheritdoc/>
    public Task<IReadOnlyList<PortalUserDto>> Handle(ListOrgUsersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ListAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PortalUserDto> Handle(InviteOrgUserCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return InviteAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PortalUserDto> Handle(UpdateOrgUserCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return UpdateAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PortalUserDto> Handle(ChangeOrgUserStatusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ChangeStatusAsync(request, cancellationToken);
    }

    private static bool IsOwner(SupplierPortalUser user) => string.Equals(user.OrgRole, SupplierPortalVocabulary.OwnerRole, StringComparison.Ordinal);

    private static bool IsSuspended(SupplierPortalUser user) => string.Equals(user.Status, SupplierPortalVocabulary.UserSuspended, StringComparison.Ordinal);

    private static void RequireOwnerForOwners(SupplierPortalUser actor, SupplierPortalUser target)
    {
        if (IsOwner(target) && !IsOwner(actor))
        {
            throw SupplierPortalErrors.OnlyOwnerManagesOwners();
        }
    }

    private async Task<(SupplierPortalIdentity Identity, SupplierPortalUser Actor)> AdminAsync(string? bearer, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(bearer, cancellationToken).ConfigureAwait(false);
        var actor = identity.User ?? throw SupplierPortalErrors.PortalUserRequired();
        return IsOwner(actor) || string.Equals(actor.OrgRole, AdminRole, StringComparison.Ordinal)
            ? (identity, actor)
            : throw SupplierPortalErrors.UserAdminRequired();
    }

    private async Task<(SupplierPortalIdentity Identity, SupplierPortalUser Actor, SupplierPortalUser Target)> ManagedAsync(string? bearer, Guid id, CancellationToken cancellationToken)
    {
        var (identity, actor) = await AdminAsync(bearer, cancellationToken).ConfigureAwait(false);
        var target = await users.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (target is null || target.SupplierId != identity.Supplier.Id)
        {
            throw SupplierPortalErrors.Missing("portal_user");
        }

        RequireOwnerForOwners(actor, target);
        return (identity, actor, target);
    }

    private async Task RequireAnotherOwnerAsync(SupplierPortalUser user, CancellationToken cancellationToken)
    {
        if (!await users.AnyAsync(
                u => u.SupplierId == user.SupplierId && u.Id != user.Id && u.OrgRole == SupplierPortalVocabulary.OwnerRole && u.Status != SupplierPortalVocabulary.UserSuspended,
                cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("last_owner", "org_role", "The organisation must keep an active owner.");
        }
    }

    private async Task<IReadOnlyList<PortalUserDto>> ListAsync(ListOrgUsersQuery request, CancellationToken cancellationToken)
    {
        var (identity, _) = await AdminAsync(request.Bearer, cancellationToken).ConfigureAwait(false);
        var supplierId = identity.Supplier.Id;
        var rows = await users.ListAsync(u => u.SupplierId == supplierId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(u => u.Name, StringComparer.OrdinalIgnoreCase).Select(PortalUserMapping.ToDto)];
    }

    private async Task<PortalUserDto> InviteAsync(InviteOrgUserCommand request, CancellationToken cancellationToken)
    {
        var (identity, actor) = await AdminAsync(request.Bearer, cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        if (string.Equals(input.OrgRole, SupplierPortalVocabulary.OwnerRole, StringComparison.Ordinal) && !IsOwner(actor))
        {
            throw SupplierPortalErrors.OnlyOwnerManagesOwners();
        }

        var supplier = identity.Supplier;
        var normalized = SupplierPortalVocabulary.NormalizeEmail(input.Email!);
        if (await users.AnyAsync(u => u.SupplierId == supplier.Id && u.NormalizedEmail == normalized, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("email_taken", "email", "This address already has a portal account.");
        }

        var user = new SupplierPortalUser
        {
            SupplierId = supplier.Id,
            Name = input.Name!.Trim(),
            Email = input.Email!.Trim(),
            NormalizedEmail = normalized,
            OrgRole = input.OrgRole!,
            Status = SupplierPortalVocabulary.UserInvited,
            Locale = input.Locale,
            InvitedAt = clock.GetUtcNow().UtcDateTime,
        };
        user.AssignTenant(supplier.TenantId);
        await users.AddAsync(user, cancellationToken).ConfigureAwait(false);
        await activity.SupplierAsync(identity, "PORTAL_USER_INVITED", "portal_user", user.Id, request.Client, cancellationToken).ConfigureAwait(false);
        _ = await accessLinks.IssueAsync(supplier, SupplierPortalVocabulary.LoginPurpose, subjectId: null, user.Email, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PortalUserMapping.ToDto(user);
    }

    private async Task<PortalUserDto> UpdateAsync(UpdateOrgUserCommand request, CancellationToken cancellationToken)
    {
        var (identity, actor, target) = await ManagedAsync(request.Bearer, request.Id, cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        if (input.OrgRole is { } role && !string.Equals(role, target.OrgRole, StringComparison.Ordinal))
        {
            if (string.Equals(role, SupplierPortalVocabulary.OwnerRole, StringComparison.Ordinal) && !IsOwner(actor))
            {
                throw SupplierPortalErrors.OnlyOwnerManagesOwners();
            }

            if (IsOwner(target))
            {
                await RequireAnotherOwnerAsync(target, cancellationToken).ConfigureAwait(false);
            }

            target.OrgRole = role;
        }

        target.Name = input.Name?.Trim() ?? target.Name;
        if (input.Locale.HasValue)
        {
            target.Locale = input.Locale.Value;
        }

        return await SaveAsync(identity, target, "PORTAL_USER_UPDATED", request.Client, cancellationToken).ConfigureAwait(false);
    }

    private async Task<PortalUserDto> ChangeStatusAsync(ChangeOrgUserStatusCommand request, CancellationToken cancellationToken)
    {
        var (identity, actor, target) = await ManagedAsync(request.Bearer, request.Id, cancellationToken).ConfigureAwait(false);
        if (!request.Suspend)
        {
            if (!IsSuspended(target))
            {
                throw SupplierPortalErrors.Invalid("portal_user_not_suspended", "status", "The user is not suspended.");
            }

            target.Status = target.LastLoginAt is null ? SupplierPortalVocabulary.UserInvited : SupplierPortalVocabulary.UserActive;
            target.SuspendedAt = null;
            return await SaveAsync(identity, target, "PORTAL_USER_REACTIVATED", request.Client, cancellationToken).ConfigureAwait(false);
        }

        if (actor.Id == target.Id)
        {
            throw SupplierPortalErrors.Invalid("cannot_suspend_yourself", "status", "You cannot suspend yourself.");
        }

        if (IsSuspended(target))
        {
            throw SupplierPortalErrors.Invalid("portal_user_already_suspended", "status", "The user is already suspended.");
        }

        if (IsOwner(target))
        {
            await RequireAnotherOwnerAsync(target, cancellationToken).ConfigureAwait(false);
        }

        target.Status = SupplierPortalVocabulary.UserSuspended;
        target.SuspendedAt = clock.GetUtcNow().UtcDateTime;
        await sessions.RevokeAsync(target.Id, exceptTokenId: null, cancellationToken).ConfigureAwait(false);
        return await SaveAsync(identity, target, "PORTAL_USER_SUSPENDED", request.Client, cancellationToken).ConfigureAwait(false);
    }

    private async Task<PortalUserDto> SaveAsync(SupplierPortalIdentity identity, SupplierPortalUser user, string action, SupplierPortalClient client, CancellationToken cancellationToken)
    {
        users.Update(user);
        await activity.SupplierAsync(identity, action, "portal_user", user.Id, client, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PortalUserMapping.ToDto(user);
    }
}
