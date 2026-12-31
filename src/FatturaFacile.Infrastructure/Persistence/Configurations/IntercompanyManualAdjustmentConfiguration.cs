// <copyright file="IntercompanyManualAdjustmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntercompanyManualAdjustment"/>.
/// </summary>
public sealed class IntercompanyManualAdjustmentConfiguration : IEntityTypeConfiguration<IntercompanyManualAdjustment>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<IntercompanyManualAdjustment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.ToTable("ic_manual_adjustments");
        _ = builder.Property(e => e.Reference).HasMaxLength(120);
        _ = builder.Property(e => e.Reason).HasMaxLength(500);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.Amount).HasPrecision(20, 4);
        _ = builder.HasIndex(e => e.RunId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
