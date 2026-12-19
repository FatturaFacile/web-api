// <copyright file="DmsStorageSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DmsStorageSetting"/> to the dms_storage_settings table.</summary>
public sealed class DmsStorageSettingConfiguration : IEntityTypeConfiguration<DmsStorageSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DmsStorageSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dms_storage_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.QuotaBytes);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
