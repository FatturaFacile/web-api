// <copyright file="StatementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Statement"/> to the Laravel table "agc_statements".
/// </summary>
public sealed class StatementConfiguration : IEntityTypeConfiguration<Statement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Statement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("agc_statements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AgentProfileId);
        _ = builder.Property(e => e.Number).HasMaxLength(Statement.NumberMaxLength).IsRequired();
        _ = builder.Property(e => e.PeriodType).HasMaxLength(PeriodTypes.MaxLength).IsRequired();
        _ = builder.Property(e => e.PeriodStart);
        _ = builder.Property(e => e.PeriodEnd);
        _ = builder.Property(e => e.Status).HasMaxLength(StatementStatuses.MaxLength).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.BaseTotal).HasPrecision(14, 2);
        _ = builder.Property(e => e.OwnCommissionTotal).HasPrecision(14, 2);
        _ = builder.Property(e => e.OverrideCommissionTotal).HasPrecision(14, 2);
        _ = builder.Property(e => e.ClawbackTotal).HasPrecision(14, 2);
        _ = builder.Property(e => e.GrossCommission).HasPrecision(14, 2);
        _ = builder.Property(e => e.EnasarcoBase).HasPrecision(14, 2);
        _ = builder.Property(e => e.EnasarcoAgent).HasPrecision(14, 2);
        _ = builder.Property(e => e.EnasarcoCompany).HasPrecision(14, 2);
        _ = builder.Property(e => e.FirrAccrual).HasPrecision(14, 2);
        _ = builder.Property(e => e.WithholdingBase).HasPrecision(14, 2);
        _ = builder.Property(e => e.WithholdingAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.VatAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.NetPayable).HasPrecision(14, 2);
        _ = builder.Property(e => e.BlockedAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.MassimaleReached);
        _ = builder.Property(e => e.FiscalSnapshot).HasConversion(PrivacyJsonConversions.JsonElementConverter, PrivacyJsonConversions.JsonElementComparer);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.SelfBillingNumber).HasMaxLength(40);
        _ = builder.Property(e => e.SelfBillingDate);
        _ = builder.Property(e => e.SelfBillingPayload).HasConversion(PrivacyJsonConversions.JsonElementConverter, PrivacyJsonConversions.JsonElementComparer);
        _ = builder.Property(e => e.PaidAt);
        _ = builder.Property(e => e.PaymentReference).HasMaxLength(120);
        _ = builder.Property(e => e.SentAt);
        _ = builder.Property(e => e.SentTo).HasMaxLength(190);
        _ = builder.Property(e => e.SentCount);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.AgentProfileId, e.PeriodStart });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
