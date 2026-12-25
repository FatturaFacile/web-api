// <copyright file="CuAutonomousRecordConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.WithholdingRecipients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CuAutonomousRecord"/> to the fiscal_cu_autonomous_records table.</summary>
public sealed class CuAutonomousRecordConfiguration : IEntityTypeConfiguration<CuAutonomousRecord>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CuAutonomousRecord> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fiscal_cu_autonomous_records");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RecipientProfileId);
        _ = builder.Property(e => e.TaxYear);
        _ = builder.Property(e => e.ReturnType).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Causal).HasMaxLength(3);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.GrossTotal).HasPrecision(14, 2);
        _ = builder.Property(e => e.NonTaxableTotal).HasPrecision(14, 2);
        _ = builder.Property(e => e.NonTaxableCode).HasMaxLength(3);
        _ = builder.Property(e => e.TaxableTotal).HasPrecision(14, 2);
        _ = builder.Property(e => e.WithholdingTotal).HasPrecision(14, 2);
        _ = builder.Property(e => e.InpsWorkerTotal).HasPrecision(14, 2);
        _ = builder.Property(e => e.InpsCompanyTotal).HasPrecision(14, 2);
        _ = builder.Property(e => e.EnasarcoTotal).HasPrecision(14, 2);
        _ = builder.Property(e => e.AvsTotal).HasPrecision(14, 2);
        _ = builder.Property(e => e.SourceTaxTotal).HasPrecision(14, 2);
        _ = builder.Property(e => e.SettlementCount);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.GeneratedAt);
        _ = builder.Property(e => e.Payload);
        _ = builder.HasIndex(e => new { e.TenantId, e.RecipientProfileId, e.TaxYear, e.ReturnType }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.TaxYear });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RecipientProfile>().WithMany().HasForeignKey(e => e.RecipientProfileId).OnDelete(DeleteBehavior.Cascade);
    }
}
