// <copyright file="IntercompanyNettingRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntercompanyNettingRun"/>.
/// </summary>
public sealed class IntercompanyNettingRunConfiguration : IEntityTypeConfiguration<IntercompanyNettingRun>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<IntercompanyNettingRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.ToTable("ic_netting_runs");
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.NetDirection).HasMaxLength(20);
        _ = builder.Property(e => e.CancelReason).HasMaxLength(500);
        _ = builder.Property(e => e.ReceivableTotal).HasPrecision(20, 4);
        _ = builder.Property(e => e.PayableTotal).HasPrecision(20, 4);
        _ = builder.Property(e => e.NetAmount).HasPrecision(20, 4);
        _ = builder.Property(e => e.FxVariance).HasPrecision(20, 4);
        _ = builder.Property(e => e.AmountVariance).HasPrecision(20, 4);
        _ = builder.Property(e => e.Version).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.GroupId, e.Status });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
