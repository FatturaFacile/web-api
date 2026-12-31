// <copyright file="TransferPricingRunLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TransferPricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TransferPricingRunLine"/> to "tp_allocation_run_lines".</summary>
public sealed class TransferPricingRunLineConfiguration : IEntityTypeConfiguration<TransferPricingRunLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TransferPricingRunLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tp_allocation_run_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.RunId);
        _ = builder.Property(l => l.AgreementId);
        _ = builder.Property(l => l.RecipientTenantId);
        _ = builder.Property(l => l.RecipientCompanyId);
        _ = builder.Property(l => l.CostClassification).HasMaxLength(32).IsRequired();
        _ = builder.Property(l => l.OriginalClassification).HasMaxLength(32);
        _ = builder.Property(l => l.OverrideNote).HasMaxLength(1000);
        _ = builder.Property(l => l.RawAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.DriverSharePct).HasPrecision(12, 6);
        _ = builder.Property(l => l.AllocatedBaseAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.MarkupPct).HasPrecision(7, 4);
        _ = builder.Property(l => l.MarkupAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.TotalLineAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.SourceReferenceType).HasMaxLength(40);
        _ = builder.Property(l => l.SourceReferenceId).HasMaxLength(100);
        _ = builder.Property(l => l.SourceDescription);
        _ = builder.Property(l => l.AccountCode).HasMaxLength(40);
        _ = builder.Property(l => l.CostCenterId);
        _ = builder.Property(l => l.PostingDate);
        _ = builder.Property(l => l.BenefitTestEvidenceJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<TransferPricingRun>().WithMany().HasForeignKey(l => l.RunId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.RunId, l.AgreementId });
        _ = builder.HasIndex(l => new { l.TenantId, l.AgreementId });
    }
}
