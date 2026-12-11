// <copyright file="DownPaymentLinkVatLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DownPaymentLinkVatLine"/> to the Laravel table "down_payment_link_vat_lines".
/// </summary>
public sealed class DownPaymentLinkVatLineConfiguration : IEntityTypeConfiguration<DownPaymentLinkVatLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DownPaymentLinkVatLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("down_payment_link_vat_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.LinkId).HasColumnName("down_payment_link_id").IsRequired();
        _ = builder.Property(e => e.VatRateId);
        _ = builder.Property(e => e.VatCode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.VatPercentage).HasPrecision(7, 3);
        _ = builder.Property(e => e.NetAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.VatAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.GrossAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.CreditedNetAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.CreditedVatAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.CreditedGrossAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.SettledNetAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.SettledVatAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.SettledGrossAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ResidualNetAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ResidualVatAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ResidualGrossAmount).HasPrecision(18, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DownPaymentLink>().WithMany().HasForeignKey(e => e.LinkId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.LinkId);
    }
}
