// <copyright file="SelfBillingRunLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps sp_self_billing_run_lines.</summary>
public sealed class SelfBillingRunLineConfiguration : IEntityTypeConfiguration<SelfBillingRunLine>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SelfBillingRunLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_self_billing_run_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RunId);
        _ = builder.Property(e => e.LineNumber);
        _ = builder.Property(e => e.SourceKind).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.SourceHeaderId);
        _ = builder.Property(e => e.SourceReference).HasMaxLength(255);
        _ = builder.Property(e => e.Description).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.Uom).HasMaxLength(20);
        _ = builder.Property(e => e.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(e => e.NetAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.VatRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.VatNature).HasMaxLength(5);
        _ = builder.Property(e => e.PerformanceDate);
        _ = builder.HasIndex(e => new { e.TenantId, e.RunId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
