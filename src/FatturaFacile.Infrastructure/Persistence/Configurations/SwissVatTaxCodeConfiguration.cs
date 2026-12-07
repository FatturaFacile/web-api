// <copyright file="SwissVatTaxCodeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SwissVat;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SwissVatTaxCode"/> to the Laravel table "swiss_vat_tax_codes": the Swiss VAT tax codes (shared rows have no tenant).
/// </summary>
public sealed class SwissVatTaxCodeConfiguration : IEntityTypeConfiguration<SwissVatTaxCode>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SwissVatTaxCode> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("swiss_vat_tax_codes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(SwissVatTaxCode.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(SwissVatTaxCode.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(SwissVatTaxCode.DescriptionMaxLength);
        _ = builder.Property(e => e.RateType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ExemptionType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.RatePercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.AfcBox).HasMaxLength(SwissVatTaxCode.AfcBoxMaxLength).IsRequired();
        _ = builder.Property(e => e.IsBezugsteuer);
        _ = builder.Property(e => e.IsInputTaxDeductible);
        _ = builder.Property(e => e.SssSectorCode).HasMaxLength(SwissVatTaxCode.SectorCodeMaxLength);
        _ = builder.Property(e => e.EffectiveFrom);
        _ = builder.Property(e => e.EffectiveTo);
        _ = builder.Property(e => e.IsActive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
