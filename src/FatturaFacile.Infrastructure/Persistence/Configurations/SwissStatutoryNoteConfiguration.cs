// <copyright file="SwissStatutoryNoteConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SwissStatutoryNote"/> to the Laravel table "gl_swiss_statutory_notes": one row per fiscal year and tenant.
/// </summary>
public sealed class SwissStatutoryNoteConfiguration : IEntityTypeConfiguration<SwissStatutoryNote>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SwissStatutoryNote> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_swiss_statutory_notes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(n => n.TenantId);
        _ = builder.Property(n => n.CompanyId);
        _ = builder.Property(n => n.FiscalYearId).IsRequired();
        _ = builder.Property(n => n.FteBand).HasMaxLength(SwissAnhangFteBands.MaxLength).IsRequired();
        _ = builder.Property(n => n.ValuationPrinciples).HasMaxLength(SwissStatutoryNote.ValuationMaxLength);
        _ = builder.Property(n => n.PledgedAssetsAmount).HasPrecision(18, SwissStatutoryNote.AmountDecimals);
        _ = builder.Property(n => n.PledgedAssetsDetails).HasMaxLength(SwissStatutoryNote.DetailsMaxLength);
        _ = builder.Property(n => n.LeasingCommitmentsAmount).HasPrecision(18, SwissStatutoryNote.AmountDecimals);
        _ = builder.Property(n => n.LeasingCommitmentsDetails).HasMaxLength(SwissStatutoryNote.DetailsMaxLength);
        _ = builder.Property(n => n.PensionFundLiabilitiesAmount).HasPrecision(18, SwissStatutoryNote.AmountDecimals);
        _ = builder.Property(n => n.PensionFundLiabilitiesDetails).HasMaxLength(SwissStatutoryNote.DetailsMaxLength);
        _ = builder.Property(n => n.FireInsuranceValuesJson).HasColumnName("fire_insurance_values");
        _ = builder.Property(n => n.SubsequentEvents).HasMaxLength(SwissStatutoryNote.SubsequentEventsMaxLength);
        _ = builder.Property(n => n.AuditorFeesAudit).HasPrecision(18, SwissStatutoryNote.AmountDecimals);
        _ = builder.Property(n => n.AuditorFeesOther).HasPrecision(18, SwissStatutoryNote.AmountDecimals);
        _ = builder.Property(n => n.ExtraDisclosuresJson).HasColumnName("extra_disclosures");

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(n => n.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<FiscalYear>().WithMany().HasForeignKey(n => n.FiscalYearId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(n => n.TenantId);
        _ = builder.HasIndex(n => n.CompanyId);
        _ = builder.HasIndex(n => new { n.TenantId, n.FiscalYearId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
