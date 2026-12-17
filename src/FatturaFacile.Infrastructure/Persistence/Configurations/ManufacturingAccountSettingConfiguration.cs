// <copyright file="ManufacturingAccountSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingAccountSetting"/>.</summary>
public sealed class ManufacturingAccountSettingConfiguration : IEntityTypeConfiguration<ManufacturingAccountSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingAccountSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_accounting_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Role).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.AccountCode).HasMaxLength(50).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.Role }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
