// <copyright file="ScimGroupMappingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of <see cref="ScimGroupMapping"/> (table "scim_group_mappings").
/// </summary>
public sealed class ScimGroupMappingConfiguration : IEntityTypeConfiguration<ScimGroupMapping>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ScimGroupMapping> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("scim_group_mappings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(m => m.TenantId);
        _ = builder.Property(m => m.GroupName).HasMaxLength(255).IsRequired();
        _ = builder.Property(m => m.Role).HasMaxLength(50).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(m => m.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(m => new { m.TenantId, m.GroupName }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
