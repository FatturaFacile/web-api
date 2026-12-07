// <copyright file="ConsolidationAdjustmentLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ConsolidationAdjustmentLine"/> to the Laravel table "gl_consolidation_adjustment_lines": the lines go with their adjustment.
/// </summary>
public sealed class ConsolidationAdjustmentLineConfiguration : IEntityTypeConfiguration<ConsolidationAdjustmentLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsolidationAdjustmentLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_consolidation_adjustment_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.RunId).IsRequired();
        _ = builder.Property(l => l.AdjustmentId).IsRequired();
        _ = builder.Property(l => l.LineNumber);
        _ = builder.Property(l => l.EntityTenantId);
        _ = builder.Property(l => l.AccountCode).HasMaxLength(ConsolidationGroup.CodeMaxLength).IsRequired();
        _ = builder.Property(l => l.AccountName).HasMaxLength(ConsolidationAccountMapping.NameMaxLength).IsRequired();
        _ = builder.Property(l => l.AccountType).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();
        _ = builder.Property(l => l.Debit).HasPrecision(18, ConsolidationRunBalance.AmountDecimals);
        _ = builder.Property(l => l.Credit).HasPrecision(18, ConsolidationRunBalance.AmountDecimals);
        _ = builder.Ignore(l => l.Net);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ConsolidationAdjustment>().WithMany().HasForeignKey(l => l.AdjustmentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => l.TenantId);
        _ = builder.HasIndex(l => new { l.RunId, l.AdjustmentId });
    }
}
