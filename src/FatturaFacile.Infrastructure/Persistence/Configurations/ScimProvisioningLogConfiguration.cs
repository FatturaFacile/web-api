// <copyright file="ScimProvisioningLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of <see cref="ScimProvisioningLog"/> (table "scim_provisioning_logs").
/// </summary>
public sealed class ScimProvisioningLogConfiguration : IEntityTypeConfiguration<ScimProvisioningLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ScimProvisioningLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("scim_provisioning_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.Resource).HasMaxLength(50).IsRequired();
        _ = builder.Property(l => l.Operation).HasMaxLength(50).IsRequired();
        _ = builder.Property(l => l.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(l => l.ResourceId).HasMaxLength(255);
        _ = builder.Property(l => l.ResourceName).HasMaxLength(255);
        _ = builder.Property(l => l.ScimTokenId);
        _ = builder.Property(l => l.Error);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.TenantId, l.CreatedAt });
    }
}
