// <copyright file="RoleAbacRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RoleAbacRule"/> to "role_abac_rules".
/// </summary>
public sealed class RoleAbacRuleConfiguration : IEntityTypeConfiguration<RoleAbacRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RoleAbacRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("role_abac_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RoleId).IsRequired();
        _ = builder.Property(e => e.Permission).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.Effect).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ConditionsJson).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Role>().WithMany().HasForeignKey(e => e.RoleId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.RoleId });
    }
}
