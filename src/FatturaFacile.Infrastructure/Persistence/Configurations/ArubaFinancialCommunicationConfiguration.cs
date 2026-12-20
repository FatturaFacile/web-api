// <copyright file="ArubaFinancialCommunicationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ArubaFinancialCommunication"/> to the aruba_financial_communications table.</summary>
public sealed class ArubaFinancialCommunicationConfiguration : IEntityTypeConfiguration<ArubaFinancialCommunication>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ArubaFinancialCommunication> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("aruba_financial_communications");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ComunicationType).HasMaxLength(10);
        _ = builder.Property(e => e.RequestId).HasMaxLength(190);
        _ = builder.Property(e => e.FileName).HasMaxLength(255);
        _ = builder.Property(e => e.FileId).HasMaxLength(190);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.Result).HasMaxLength(255);
        _ = builder.Property(e => e.NotifyResult).HasMaxLength(255);
        _ = builder.Property(e => e.ElaboratedResult).HasMaxLength(255);
        _ = builder.Property(e => e.ReceiptAt);
        _ = builder.Property(e => e.PddAvailable);
        _ = builder.Property(e => e.PddPath).HasMaxLength(500);
        _ = builder.Property(e => e.Error).HasMaxLength(1000);
        _ = builder.Property(e => e.SourcePath).HasMaxLength(500);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.LastCheckedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.RequestId });
    }
}
