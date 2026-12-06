// <copyright file="BaseEnterpriseEntityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.UnitTests.Domain.Primitives;

public sealed class BaseEnterpriseEntityTests
{
    private static readonly DateTime Now = new(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

    [Fact]
    public void Constructor_AssignsVersion7Identity()
    {
        var entity = new Role("key", "Name");

        Assert.NotEqual(Guid.Empty, entity.Id);
        Assert.Equal(7, entity.Id.Version);
        Assert.Null(entity.CreatedAt);
        Assert.False(entity.IsDeleted);
    }

    [Fact]
    public void EnsureIdentity_ExistingId_KeepsIt()
    {
        var entity = new Role("key", "Name");
        var id = entity.Id;

        entity.EnsureIdentity();

        Assert.Equal(id, entity.Id);
    }

    [Fact]
    public void EnsureIdentity_EmptyId_GeneratesNewId()
    {
        var entity = new Role("key", "Name");
        typeof(BaseEnterpriseEntity).GetProperty(nameof(BaseEnterpriseEntity.Id))!.SetValue(entity, Guid.Empty);

        entity.EnsureIdentity();

        Assert.NotEqual(Guid.Empty, entity.Id);
    }

    [Fact]
    public void StampCreated_SetsCreatedAndUpdated()
    {
        var entity = new Role("key", "Name");
        var user = Guid.NewGuid();

        entity.StampCreated(Now, user);

        Assert.Equal(Now, entity.CreatedAt);
        Assert.Equal(user, entity.CreatedBy);
        Assert.Equal(Now, entity.UpdatedAt);
        Assert.Equal(user, entity.UpdatedBy);
    }

    [Fact]
    public void StampUpdated_SetsOnlyUpdated()
    {
        var entity = new Role("key", "Name");
        var later = Now.AddHours(1);

        entity.StampUpdated(later, by: null);

        Assert.Null(entity.CreatedAt);
        Assert.Equal(later, entity.UpdatedAt);
        Assert.Null(entity.UpdatedBy);
    }

    [Fact]
    public void MarkDeleted_And_Restore_ToggleSoftDeletion()
    {
        var entity = new Role("key", "Name");
        var user = Guid.NewGuid();

        entity.MarkDeleted(Now, user);

        Assert.True(entity.IsDeleted);
        Assert.Equal(Now, entity.DeletedAt);
        Assert.Equal(user, entity.DeletedBy);

        entity.Restore();

        Assert.False(entity.IsDeleted);
        Assert.Null(entity.DeletedAt);
        Assert.Null(entity.DeletedBy);
    }
}
