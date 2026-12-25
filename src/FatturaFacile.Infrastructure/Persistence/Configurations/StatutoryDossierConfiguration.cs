// <copyright file="StatutoryDossierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.StatutoryFinancials;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="StatutoryDossier"/> to "sfs_dossiers".</summary>
public sealed class StatutoryDossierConfiguration : IEntityTypeConfiguration<StatutoryDossier>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StatutoryDossier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sfs_dossiers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(d => d.TenantId);
        _ = builder.Property(d => d.CompanyId);
        _ = builder.Property(d => d.FiscalYearId);
        _ = builder.Property(d => d.ComparativePriorYearId);
        _ = builder.Property(d => d.Title).HasMaxLength(160);
        _ = builder.Property(d => d.AccountingStandard).HasMaxLength(24).IsRequired();
        _ = builder.Property(d => d.Status).HasMaxLength(24).IsRequired();
        _ = builder.Property(d => d.RoundingMode).HasMaxLength(24).IsRequired();
        _ = builder.Property(d => d.IncomeStatementMethod).HasMaxLength(16).IsRequired();
        _ = builder.Property(d => d.CashFlowMethod).HasMaxLength(16).IsRequired();
        _ = builder.Property(d => d.Locale).HasMaxLength(2).IsRequired();
        _ = builder.Property(d => d.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(d => d.ShareCapital).HasPrecision(18, 4);
        _ = builder.Property(d => d.OptionsJson);
        _ = builder.Property(d => d.AllocationInputsJson);
        _ = builder.Property(d => d.ProfitAllocationJson);
        _ = builder.Property(d => d.HiddenReservesJson);
        _ = builder.Property(d => d.HiddenReservesResultJson);
        _ = builder.Property(d => d.BalanceSheetJson);
        _ = builder.Property(d => d.IncomeStatementJson);
        _ = builder.Property(d => d.CashFlowJson);
        _ = builder.Property(d => d.QuadratureJson);
        _ = builder.Property(d => d.ReclassificationJson);
        _ = builder.Property(d => d.EligibilityJson);
        _ = builder.Property(d => d.NetResult).HasPrecision(18, 4);
        _ = builder.Property(d => d.ValidationStatus).HasMaxLength(16).IsRequired();
        _ = builder.Property(d => d.XbrlArtifactId);
        _ = builder.Property(d => d.GeneratedAt);
        _ = builder.Property(d => d.ValidatedAt);
        _ = builder.Property(d => d.LockedAt);
        _ = builder.Property(d => d.FiledAt);
        _ = builder.Property(d => d.FilingReference).HasMaxLength(120);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(d => new { d.TenantId, d.FiscalYearId });
    }
}
