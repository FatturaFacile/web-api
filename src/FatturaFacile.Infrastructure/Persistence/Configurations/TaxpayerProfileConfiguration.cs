// <copyright file="TaxpayerProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxPayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxpayerProfile"/> to the tpc_taxpayer_profiles table.</summary>
public sealed class TaxpayerProfileConfiguration : IEntityTypeConfiguration<TaxpayerProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxpayerProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tpc_taxpayer_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.FiscalCode).HasMaxLength(16);
        _ = builder.Property(e => e.VatNumber).HasMaxLength(20);
        _ = builder.Property(e => e.TaxpayerName).HasMaxLength(100);
        _ = builder.Property(e => e.CantonCode).HasMaxLength(2);
        _ = builder.Property(e => e.SwissVatMethod).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SwissUid).HasMaxLength(20);
        _ = builder.Property(e => e.OverdueTaxRollsAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.DebtorIban).HasMaxLength(34);
        _ = builder.Property(e => e.InpsMatricola).HasMaxLength(20);
        _ = builder.Property(e => e.InpsOfficeCode).HasMaxLength(6);
        _ = builder.Property(e => e.InailOfficeCode).HasMaxLength(10);
        _ = builder.Property(e => e.InailPosition).HasMaxLength(12);
        _ = builder.HasIndex(e => e.TenantId).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
