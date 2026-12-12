// <copyright file="RebateSettlementLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Rebates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RebateSettlementLine"/> to the Laravel table "rebate_settlement_lines".
/// </summary>
public sealed class RebateSettlementLineConfiguration : IEntityTypeConfiguration<RebateSettlementLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RebateSettlementLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rebate_settlement_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.SettlementId).IsRequired();
        _ = builder.Property(e => e.LineType).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.PassiveInvoiceId);
        _ = builder.Property(e => e.Reference).HasMaxLength(RebateSettlementLine.ReferenceMaxLength);
        _ = builder.Property(e => e.ReferenceDate);
        _ = builder.Property(e => e.NetAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.RebateAmount).HasPrecision(15, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RebateSettlement>().WithMany().HasForeignKey(e => e.SettlementId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.SettlementId });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
