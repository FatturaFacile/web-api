// <copyright file="DmsRetentionPolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DmsRetentionPolicy"/> to the dms_retention_policies table.</summary>
public sealed class DmsRetentionPolicyConfiguration : IEntityTypeConfiguration<DmsRetentionPolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DmsRetentionPolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dms_retention_policies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(190);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(100);
        _ = builder.Property(e => e.RetentionMonths);
        _ = builder.Property(e => e.Action).HasMaxLength(20);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
