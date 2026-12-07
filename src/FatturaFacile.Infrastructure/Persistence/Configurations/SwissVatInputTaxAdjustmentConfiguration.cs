// <copyright file="SwissVatInputTaxAdjustmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SwissVat;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SwissVatInputTaxAdjustment"/> to the Laravel table "swiss_vat_input_tax_adjustments": the input tax adjustments of the Swiss VAT return.
/// </summary>
public sealed class SwissVatInputTaxAdjustmentConfiguration : IEntityTypeConfiguration<SwissVatInputTaxAdjustment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SwissVatInputTaxAdjustment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("swiss_vat_input_tax_adjustments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SwissVatReturnId);
        _ = builder.Property(e => e.AdjustmentType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.AfcBox).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.EffectiveDate);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.AssetCategory).HasMaxLength(20);
        _ = builder.Property(e => e.Description).HasMaxLength(SwissVatInputTaxAdjustment.DescriptionMaxLength).IsRequired();
        _ = builder.Property(e => e.ReferenceDocument).HasMaxLength(SwissVatInputTaxAdjustment.ReferenceMaxLength);
        _ = builder.Property(e => e.OriginalCostChf).HasPrecision(18, 2);
        _ = builder.Property(e => e.OriginalVatRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.YearsElapsed);
        _ = builder.Property(e => e.PrivateOrExemptRatio).HasPrecision(5, 2);
        _ = builder.Property(e => e.AdjustmentAmountChf).HasPrecision(18, 2);
        _ = builder.Property(e => e.LegalBasis).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(SwissVatInputTaxAdjustment.NotesMaxLength);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Ignore(e => e.IsDraft);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SwissVatReturn>().WithMany().HasForeignKey(e => e.SwissVatReturnId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear, e.Status });
    }
}
