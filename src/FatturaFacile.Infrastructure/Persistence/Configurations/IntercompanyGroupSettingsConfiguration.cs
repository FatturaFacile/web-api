// <copyright file="IntercompanyGroupSettingsConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntercompanyGroupSettings"/>.
/// </summary>
public sealed class IntercompanyGroupSettingsConfiguration : IEntityTypeConfiguration<IntercompanyGroupSettings>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<IntercompanyGroupSettings> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.ToTable("ic_group_settings");
        _ = builder.Property(e => e.MirrorMode).HasMaxLength(20);
        _ = builder.Property(e => e.DefaultStandard).HasMaxLength(20);
        _ = builder.Property(e => e.AmountTolerance).HasPrecision(20, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.GroupId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
