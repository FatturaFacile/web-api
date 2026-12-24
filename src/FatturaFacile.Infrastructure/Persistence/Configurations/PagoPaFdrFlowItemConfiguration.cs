// <copyright file="PagoPaFdrFlowItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PagoPaFdrFlowItem"/> to the pagopa_fdr_flow_items table.</summary>
public sealed class PagoPaFdrFlowItemConfiguration : IEntityTypeConfiguration<PagoPaFdrFlowItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PagoPaFdrFlowItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pagopa_fdr_flow_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.FdrFlowId);
        _ = builder.Property(e => e.DebtPositionId);
        _ = builder.Property(e => e.InstallmentId);
        _ = builder.Property(e => e.Iuv).HasMaxLength(35).IsRequired();
        _ = builder.Property(e => e.Iur).HasMaxLength(35).IsRequired();
        _ = builder.Property(e => e.PaidAmountCents);
        _ = builder.Property(e => e.OutcomeCode).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.SettlementDate);
        _ = builder.Property(e => e.MatchStatus).HasMaxLength(20).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PagoPaFdrFlow>().WithMany().HasForeignKey(e => e.FdrFlowId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PagoPaDebtPosition>().WithMany().HasForeignKey(e => e.DebtPositionId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<PagoPaInstallment>().WithMany().HasForeignKey(e => e.InstallmentId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => e.FdrFlowId);
    }
}
