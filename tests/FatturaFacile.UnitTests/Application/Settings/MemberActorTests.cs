// <copyright file="MemberActorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Settings.Members;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Application.Settings;

/// <summary>Who may change which membership.</summary>
public sealed class MemberActorTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private static readonly Guid Admin = Guid.NewGuid();
    private static readonly Guid Owner = Guid.NewGuid();
    private static readonly Guid Clerk = Guid.NewGuid();

    /// <summary>An administrator changes members, but neither themselves, an owner, nor a stranger.</summary>
    [Fact]
    public void Administrator_IsBoundByTheOwnerRules()
    {
        var actor = Actor(isOwner: false);

        Assert.Equal(Clerk, actor.RequireChangeable(Clerk).UserId);
        _ = Assert.Throws<ConflictException>(() => actor.RequireChangeable(Admin));
        _ = Assert.Throws<ForbiddenAccessException>(() => actor.RequireChangeable(Owner));
        _ = Assert.Throws<EntityNotFoundException>(() => actor.RequireChangeable(Guid.NewGuid()));
        _ = Assert.Throws<ForbiddenAccessException>(() => actor.EnsureMayGrant(TenantRoles.Owner));
        actor.EnsureMayGrant(TenantRoles.Admin);
    }

    /// <summary>An owner may grant the owner role and change another owner.</summary>
    [Fact]
    public void Owner_MayGrantAndChangeOwners()
    {
        var actor = Actor(isOwner: true);

        actor.EnsureMayGrant(TenantRoles.Owner);
        Assert.Equal(Owner, actor.RequireChangeable(Owner).UserId);
    }

    private static MemberActor Actor(bool isOwner) => new(
        Tenant,
        Admin,
        isOwner,
        [new TenantMembership(Tenant, Admin, TenantRoles.Admin), new TenantMembership(Tenant, Owner, TenantRoles.Owner), new TenantMembership(Tenant, Clerk)]);
}
