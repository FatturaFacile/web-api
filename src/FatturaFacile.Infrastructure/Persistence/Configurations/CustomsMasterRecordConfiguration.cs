// <copyright file="CustomsMasterRecordConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsMasterRecord"/> to the customs_master_records table.</summary>
public sealed class CustomsMasterRecordConfiguration : IEntityTypeConfiguration<CustomsMasterRecord>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsMasterRecord> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_master_records");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DataType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Code).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.TariffCode).HasMaxLength(12);
        _ = builder.Property(e => e.NameDe).HasMaxLength(500);
        _ = builder.Property(e => e.NameFr).HasMaxLength(500);
        _ = builder.Property(e => e.NameIt).HasMaxLength(500);
        _ = builder.Property(e => e.NameEn).HasMaxLength(500);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.Source).HasMaxLength(60);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.DataType, e.Code });
        _ = builder.HasIndex(e => new { e.TenantId, e.DataType, e.Code });
    }
}
