// <copyright file="PrjRetentionLedgerEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjRetentionLedgerEntry"/>.</summary>
public sealed class PrjRetentionLedgerEntryConfiguration : IEntityTypeConfiguration<PrjRetentionLedgerEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjRetentionLedgerEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_retention_ledger_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.BillingContractId);
        _ = builder.Property(e => e.SalCertificateId);
        _ = builder.Property(e => e.EntryType).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(18, 4);
        _ = builder.Property(e => e.EntryDate);
        _ = builder.Property(e => e.Reason).HasMaxLength(255);
        _ = builder.Property(e => e.BillingEventId);
        _ = builder.HasIndex(e => new { e.TenantId, e.BillingContractId });
    }
}
