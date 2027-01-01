// <copyright file="SupplierMasterProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.SupplierMaster;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SupplierMasterProfile"/> to "supplier_master_profiles".</summary>
public sealed class SupplierMasterProfileConfiguration : IEntityTypeConfiguration<SupplierMasterProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierMasterProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("supplier_master_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CountryCode).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.LegalName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.TradeName).HasMaxLength(255);
        _ = builder.Property(e => e.SupplierType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.DefaultPaymentMethod).HasMaxLength(40);
        _ = builder.Property(e => e.UidNumber).HasMaxLength(20);
        _ = builder.Property(e => e.UidVatSuffix).HasMaxLength(4);
        _ = builder.Property(e => e.AvsStatus).HasMaxLength(30);
        _ = builder.Property(e => e.SuvaNumber).HasMaxLength(40);
        _ = builder.Property(e => e.SuvaStatus).HasMaxLength(30);
        _ = builder.Property(e => e.LegalForm).HasMaxLength(40);
        _ = builder.Property(e => e.LegalSeat).HasMaxLength(150);
        _ = builder.Property(e => e.Iban).HasMaxLength(34);
        _ = builder.Property(e => e.QrReferenceType).HasMaxLength(4);
        _ = builder.Property(e => e.Bic).HasMaxLength(11);
        _ = builder.Property(e => e.ClearingNumber).HasMaxLength(10);
        _ = builder.Property(e => e.PartitaIva).HasMaxLength(16);
        _ = builder.Property(e => e.CodiceFiscale).HasMaxLength(16);
        _ = builder.Property(e => e.SdiCode).HasMaxLength(7);
        _ = builder.Property(e => e.PecEmail).HasMaxLength(255);
        _ = builder.Property(e => e.RegimeFiscale).HasMaxLength(4);
        _ = builder.Property(e => e.WithholdingReasonCode).HasMaxLength(4);
        _ = builder.Property(e => e.PensionFundType).HasMaxLength(4);
        _ = builder.Property(e => e.MinimumOrderValue).HasPrecision(15, 2);
        _ = builder.Property(e => e.ChVatRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.WithholdingRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.WithholdingTaxableBasePercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.PensionFundRate).HasPrecision(5, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Supplier>().WithMany().HasForeignKey(e => e.SupplierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
    }
}
