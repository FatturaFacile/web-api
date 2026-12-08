// <copyright file="ScimUserDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Scim;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Iam.Scim;

/// <summary>
/// <see cref="IScimUserDirectory"/> over the Identity accounts and the tenant memberships. An account is global and
/// may belong to several tenants, so an identity provider can only rename an account that belongs to its tenant alone
/// and can never touch the owner of the tenant. Memberships are staged on the shared database context: the caller
/// saves them.
/// </summary>
/// <param name="context">The database context.</param>
/// <param name="users">The Identity user manager.</param>
/// <param name="clock">The clock.</param>
public sealed class ScimUserDirectory(ApplicationDbContext context, UserManager<ApplicationUser> users, IDateTimeProvider clock) : IScimUserDirectory
{
    /// <summary>
    /// The error code of an attempt to change the owner of a tenant.
    /// </summary>
    public const string OwnerProtectedCode = "scim_owner_protected";

    /// <inheritdoc/>
    public async Task<ScimUserPage> ListAsync(Guid tenantId, string? userName, int startIndex, int count, CancellationToken cancellationToken)
    {
        var query = MembersOf(tenantId).AsNoTracking();
        if (!string.IsNullOrWhiteSpace(userName))
        {
            var normalized = userName.Trim().ToUpperInvariant();
            query = query.Where(x => x.User.NormalizedEmail == normalized);
        }

        var total = await query.CountAsync(cancellationToken).ConfigureAwait(false);
        var rows = await query.OrderBy(x => x.User.Email).Skip(startIndex - 1).Take(count).ToListAsync(cancellationToken).ConfigureAwait(false);
        return new ScimUserPage([.. rows.Select(x => ToResource(x.User, x.Membership))], total, startIndex);
    }

    /// <inheritdoc/>
    public async Task<ScimUserResource?> FindAsync(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var row = await MembersOf(tenantId).AsNoTracking().FirstOrDefaultAsync(x => x.User.Id == id, cancellationToken).ConfigureAwait(false);
        return row is null ? null : ToResource(row.User, row.Membership);
    }

    /// <inheritdoc/>
    public Task<ScimUserResource?> CreateAsync(Guid tenantId, ScimUserDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return CreateCoreAsync(tenantId, draft, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ScimUserResource?> ReplaceAsync(Guid tenantId, Guid id, ScimUserDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return ReplaceCoreAsync(tenantId, id, draft, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> RemoveAsync(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var row = await MembersOf(tenantId).FirstOrDefaultAsync(x => x.User.Id == id, cancellationToken).ConfigureAwait(false);
        if (row is null)
        {
            return false;
        }

        RequireNotOwner(row.Membership);
        if (row.User.ActiveTenantId == tenantId)
        {
            row.User.ActiveTenantId = null;
        }

        _ = context.TenantMemberships.Remove(row.Membership);
        return true;
    }

    /// <inheritdoc/>
    public Task<bool> SetRoleAsync(Guid tenantId, Guid id, string role, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(role);
        return SetRoleCoreAsync(tenantId, id, role, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<ScimUserResource>> ListByRoleAsync(Guid tenantId, string role, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(role);
        return ListByRoleCoreAsync(tenantId, role, cancellationToken);
    }

    private static string DisplayNameOf(ScimUserDraft draft, string fallback) =>
        string.IsNullOrWhiteSpace(draft.DisplayName) ? fallback : draft.DisplayName.Trim();

    private static void RequireNotOwner(TenantMembership membership)
    {
        if (membership.IsOwner)
        {
            throw new ForbiddenAccessException(OwnerProtectedCode, "The owner of the tenant cannot be changed through SCIM.");
        }
    }

    private static ScimUserResource ToResource(ApplicationUser user, TenantMembership membership) => new(
        user.Id,
        user.Email ?? string.Empty,
        user.Email ?? string.Empty,
        user.Name,
        user.IsActive && !membership.IsSuspended,
        membership.Role,
        user.CreatedAt);

    private IQueryable<MemberRow> MembersOf(Guid tenantId) =>
        from membership in context.TenantMemberships
        join user in context.Users on membership.UserId equals user.Id
        where membership.TenantId == tenantId
        select new MemberRow { User = user, Membership = membership };

    private async Task<ScimUserResource?> CreateCoreAsync(Guid tenantId, ScimUserDraft draft, CancellationToken cancellationToken)
    {
        var email = draft.UserName!.Trim();
        var user = await users.FindByEmailAsync(email).ConfigureAwait(false);
        if (user is not null && await context.TenantMemberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == user.Id, cancellationToken).ConfigureAwait(false))
        {
            return null;
        }

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                Name = DisplayNameOf(draft, email),
                IsActive = draft.Active,
                ActiveTenantId = tenantId,
            };
            var created = await users.CreateAsync(user).ConfigureAwait(false);
            if (!created.Succeeded)
            {
                throw RequestValidationException.ForField("userName", created.Errors.First().Description);
            }
        }

        var membership = new TenantMembership(tenantId, user.Id, draft.Role ?? ProvisionableRoles.Default);
        if (!draft.Active)
        {
            membership.Suspend(clock.UtcNow);
        }

        _ = await context.TenantMemberships.AddAsync(membership, cancellationToken).ConfigureAwait(false);
        return ToResource(user, membership);
    }

    private async Task<ScimUserResource?> ReplaceCoreAsync(Guid tenantId, Guid id, ScimUserDraft draft, CancellationToken cancellationToken)
    {
        var row = await MembersOf(tenantId).FirstOrDefaultAsync(x => x.User.Id == id, cancellationToken).ConfigureAwait(false);
        if (row is null)
        {
            return null;
        }

        var (user, membership) = (row.User, row.Membership);
        RequireNotOwner(membership);
        if (await context.TenantMemberships.CountAsync(m => m.UserId == id, cancellationToken).ConfigureAwait(false) == 1)
        {
            await RenameAsync(user, draft).ConfigureAwait(false);
        }

        if (draft.Active)
        {
            membership.Reactivate();
        }
        else if (!membership.IsSuspended)
        {
            membership.Suspend(clock.UtcNow);
        }

        if (draft.Role is not null)
        {
            membership.ChangeRole(draft.Role);
        }

        return ToResource(user, membership);
    }

    private async Task<bool> SetRoleCoreAsync(Guid tenantId, Guid id, string role, CancellationToken cancellationToken)
    {
        var membership = await context.TenantMemberships.FirstOrDefaultAsync(m => m.TenantId == tenantId && m.UserId == id, cancellationToken).ConfigureAwait(false);
        if (membership is null)
        {
            return false;
        }

        RequireNotOwner(membership);
        membership.ChangeRole(role);
        return true;
    }

    private async Task<IReadOnlyList<ScimUserResource>> ListByRoleCoreAsync(Guid tenantId, string role, CancellationToken cancellationToken)
    {
        var rows = await MembersOf(tenantId).AsNoTracking().Where(x => x.Membership.Role == role).OrderBy(x => x.User.Email).ToListAsync(cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(x => ToResource(x.User, x.Membership))];
    }

    private async Task RenameAsync(ApplicationUser user, ScimUserDraft draft)
    {
        var email = draft.UserName!.Trim();
        if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            var taken = await users.FindByEmailAsync(email).ConfigureAwait(false);
            if (taken is not null && taken.Id != user.Id)
            {
                throw new ConflictException("scim_unique", "A user with this userName already exists.");
            }

            user.Email = email;
            user.NormalizedEmail = email.ToUpperInvariant();
            user.UserName = email;
            user.NormalizedUserName = email.ToUpperInvariant();
        }

        user.Name = DisplayNameOf(draft, email);
    }

    /// <summary>A membership with its account. Member initialisation, not a constructor: EF Core can only filter and order on members it sees being assigned.</summary>
    private sealed record MemberRow
    {
        public required ApplicationUser User { get; init; }

        public required TenantMembership Membership { get; init; }
    }
}
