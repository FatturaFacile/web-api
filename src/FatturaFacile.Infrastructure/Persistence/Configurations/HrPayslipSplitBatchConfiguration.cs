// <copyright file="HrPayslipSplitBatchConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayslipSplitBatch"/>.</summary>
public sealed class HrPayslipSplitBatchConfiguration : IEntityTypeConfiguration<PayslipSplitBatch>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayslipSplitBatch> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_payslip_split_batches");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LegalEntityId);
        _ = builder.Property(e => e.UploadedByUserId);
        _ = builder.Property(e => e.OriginalFilename).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.SourcePath).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.DocumentType).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.PeriodYear);
        _ = builder.Property(e => e.PeriodMonth);
        _ = builder.Property(e => e.Status).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.TotalPages);
        _ = builder.Property(e => e.MatchedPages);
        _ = builder.Property(e => e.UnmatchedPages);
        _ = builder.Property(e => e.UnmatchedReport);
        _ = builder.HasIndex(e => new { e.TenantId, e.PeriodYear, e.PeriodMonth });
    }
}
