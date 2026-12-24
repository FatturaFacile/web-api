// <copyright file="PagoPaFdrFlowConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PagoPaFdrFlow"/> to the pagopa_fdr_flows table.</summary>
public sealed class PagoPaFdrFlowConfiguration : IEntityTypeConfiguration<PagoPaFdrFlow>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PagoPaFdrFlow> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pagopa_fdr_flows");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ConfigId);
        _ = builder.Property(e => e.FlowId).HasMaxLength(70).IsRequired();
        _ = builder.Property(e => e.FlowDate);
        _ = builder.Property(e => e.PspId).HasMaxLength(255);
        _ = builder.Property(e => e.PspName).HasMaxLength(255);
        _ = builder.Property(e => e.Iur).HasMaxLength(35).IsRequired();
        _ = builder.Property(e => e.RegulationDate);
        _ = builder.Property(e => e.TotalPaymentsCount);
        _ = builder.Property(e => e.TotalAmountCents);
        _ = builder.Property(e => e.RawPayload);
        _ = builder.Property(e => e.MatchedBankTransactionId);
        _ = builder.Property(e => e.ReconciliationStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DiscrepancyCents);
        _ = builder.Property(e => e.DiscrepancyNotes);
        _ = builder.Property(e => e.ReconciledAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PagoPaIntermediaryConfig>().WithMany().HasForeignKey(e => e.ConfigId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<BankStatementLine>().WithMany().HasForeignKey(e => e.MatchedBankTransactionId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.Iur }).HasDatabaseName("pagopafdr_iur_idx");
        _ = builder.HasIndex(e => new { e.ConfigId, e.FlowId });
    }
}
