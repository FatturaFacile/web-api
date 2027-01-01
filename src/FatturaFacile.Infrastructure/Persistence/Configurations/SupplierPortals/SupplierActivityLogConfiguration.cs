// <copyright file="SupplierActivityLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="SupplierActivityLog"/> to "sp_activity_logs".</summary>
public sealed class SupplierActivityLogConfiguration : IEntityTypeConfiguration<SupplierActivityLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierActivityLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_activity_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.ActorType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ActorId);
        _ = builder.Property(e => e.Action).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.SubjectType).HasMaxLength(60);
        _ = builder.Property(e => e.SubjectId);
        _ = builder.Property(e => e.IpAddress).HasMaxLength(64);
        _ = builder.Property(e => e.UserAgent).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
