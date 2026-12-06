// <copyright file="TenantMembershipConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TenantMembership"/> to the pivot "tenant_user"; the permissions are a JSON array column.
/// </summary>
public sealed class TenantMembershipConfiguration : IEntityTypeConfiguration<TenantMembership>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TenantMembership> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tenant_user");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(m => m.TenantId).IsRequired();
        _ = builder.Property(m => m.UserId).IsRequired();
        _ = builder.Property(m => m.Role).HasMaxLength(50).IsRequired();
        _ = builder.Property(m => m.SuspendedAt);
        _ = builder.Ignore(m => m.Permissions);
        _ = builder.Ignore(m => m.IsSuspended);
        _ = builder.Ignore(m => m.IsOwner);
        _ = builder.Property<List<string>>("_permissions")
            .HasColumnName("permissions")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(m => m.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(m => new { m.TenantId, m.UserId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(m => m.UserId);
    }
}
