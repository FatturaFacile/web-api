// <copyright file="RfqLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RfqLine"/> to "procurement_rfq_lines".
/// </summary>
public sealed class RfqLineConfiguration : IEntityTypeConfiguration<RfqLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RfqLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("procurement_rfq_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.LineNumber);
        _ = builder.Property(l => l.CustomItemCode).HasMaxLength(100);
        _ = builder.Property(l => l.InternalSku).HasMaxLength(100);
        _ = builder.Property(l => l.Description).HasMaxLength(255).IsRequired();
        _ = builder.Property(l => l.TechnicalSpecifications);
        _ = builder.Property(l => l.Quantity).HasPrecision(12, 4);
        _ = builder.Property(l => l.Uom).HasMaxLength(20).IsRequired();
        _ = builder.Property(l => l.TargetUnitPrice).HasPrecision(18, 4);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Rfq>().WithMany().HasForeignKey(l => l.RfqId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => l.RfqId);
    }
}
