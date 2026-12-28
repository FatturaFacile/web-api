// <copyright file="DailyCorrispettivoConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DailyCorrispettivo"/> to the Laravel table "daily_corrispettivi".
/// </summary>
public sealed class DailyCorrispettivoConfiguration : IEntityTypeConfiguration<DailyCorrispettivo>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DailyCorrispettivo> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("daily_corrispettivi");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BusinessDate);
        _ = builder.Property(e => e.TaxRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.VatNature).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.SalesNet).HasPrecision(15, 2);
        _ = builder.Property(e => e.SalesTax).HasPrecision(15, 2);
        _ = builder.Property(e => e.SalesGross).HasPrecision(15, 2);
        _ = builder.Property(e => e.VoidedGross).HasPrecision(15, 2);
        _ = builder.Property(e => e.ReturnedGross).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalNet).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalTax).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalGross).HasPrecision(15, 2);
        _ = builder.Property(e => e.DocumentCount);
        _ = builder.Property(e => e.Gateway).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.GatewayStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.GatewayReference).HasMaxLength(100);
        _ = builder.Property(e => e.GatewayError).HasMaxLength(500);
        _ = builder.Property(e => e.TransmissionKey);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.BusinessDate, e.TaxRate, e.VatNature }).IsUnique();
    }
}
