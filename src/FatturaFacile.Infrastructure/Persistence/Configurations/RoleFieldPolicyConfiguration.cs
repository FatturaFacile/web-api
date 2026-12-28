// <copyright file="RoleFieldPolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RoleFieldPolicy"/> to "role_field_policies".
/// </summary>
public sealed class RoleFieldPolicyConfiguration : IEntityTypeConfiguration<RoleFieldPolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RoleFieldPolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("role_field_policies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RoleId).IsRequired();
        _ = builder.Property(e => e.Resource).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.Field).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.Visibility).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Kind).HasMaxLength(10).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Role>().WithMany().HasForeignKey(e => e.RoleId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.RoleId });
    }
}
