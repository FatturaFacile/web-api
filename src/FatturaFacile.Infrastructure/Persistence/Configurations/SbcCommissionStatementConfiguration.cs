// <copyright file="SbcCommissionStatementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcCommissionStatement"/> to "sbc_commission_statements". The tenant cascades on delete.
/// </summary>
public sealed class SbcCommissionStatementConfiguration : IEntityTypeConfiguration<SbcCommissionStatement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcCommissionStatement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_commission_statements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.StatementNumber).HasColumnName("statement_number").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.AgentName).HasColumnName("agent_name").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.AgentJurisdiction).HasColumnName("agent_jurisdiction").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.AccrualBasis).HasColumnName("accrual_basis").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.PeriodLabel).HasColumnName("period_label").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.CommissionableBase).HasColumnName("commissionable_base").HasPrecision(18, 2);
        _ = builder.Property(e => e.TierRules).HasColumnName("tier_rules");
        _ = builder.Property(e => e.SplitOverridePct).HasColumnName("split_override_pct").HasPrecision(18, 2);
        _ = builder.Property(e => e.GrossCommissionAmount).HasColumnName("gross_commission_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.EnasarcoCompanyAmount).HasColumnName("enasarco_company_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.EnasarcoAgentWithholding).HasColumnName("enasarco_agent_withholding").HasPrecision(18, 2);
        _ = builder.Property(e => e.FirrAccrualAmount).HasColumnName("firr_accrual_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.NetPayableAmount).HasColumnName("net_payable_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.Status).HasColumnName("status").HasMaxLength(255).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
