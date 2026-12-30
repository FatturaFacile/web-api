// <copyright file="CorporateConsolidationLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CorporateConsolidationLine"/> to "consolidation_lines".</summary>
public sealed class CorporateConsolidationLineConfiguration : IEntityTypeConfiguration<CorporateConsolidationLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CorporateConsolidationLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("consolidation_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RunId);
        _ = builder.Property(e => e.AccountCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.AccountName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.AccountType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.NormalBalance).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.AggregatedDebit).HasPrecision(18, 4);
        _ = builder.Property(e => e.AggregatedCredit).HasPrecision(18, 4);
        _ = builder.Property(e => e.EliminationDebit).HasPrecision(18, 4);
        _ = builder.Property(e => e.EliminationCredit).HasPrecision(18, 4);
        _ = builder.Property(e => e.ConsolidatedDebit).HasPrecision(18, 4);
        _ = builder.Property(e => e.ConsolidatedCredit).HasPrecision(18, 4);
        _ = builder.Property<IReadOnlyList<CorporateConsolidationShare>?>(nameof(CorporateConsolidationLine.CompanyBreakdown)).HasJsonListConversion().IsRequired();
        _ = builder.HasOne<CorporateConsolidationRun>().WithMany().HasForeignKey(e => e.RunId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.RunId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
