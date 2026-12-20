// <copyright file="ArubaTransmissionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ArubaTransmission"/> to the aruba_transmissions table.</summary>
public sealed class ArubaTransmissionConfiguration : IEntityTypeConfiguration<ArubaTransmission>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ArubaTransmission> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("aruba_transmissions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Direction).HasMaxLength(3);
        _ = builder.Property(e => e.ArubaId).HasMaxLength(190);
        _ = builder.Property(e => e.Filename).HasMaxLength(255);
        _ = builder.Property(e => e.SdiId).HasMaxLength(60);
        _ = builder.Property(e => e.StatusCode);
        _ = builder.Property(e => e.Status).HasMaxLength(30);
        _ = builder.Property(e => e.StatusDescription).HasMaxLength(500);
        _ = builder.Property(e => e.DocType).HasMaxLength(60);
        _ = builder.Property(e => e.InvoiceType).HasMaxLength(20);
        _ = builder.Property(e => e.SenderDescription).HasMaxLength(255);
        _ = builder.Property(e => e.SenderVatCode).HasMaxLength(30);
        _ = builder.Property(e => e.SenderFiscalCode).HasMaxLength(30);
        _ = builder.Property(e => e.ReceiverDescription).HasMaxLength(255);
        _ = builder.Property(e => e.ReceiverVatCode).HasMaxLength(30);
        _ = builder.Property(e => e.ReceiverFiscalCode).HasMaxLength(30);
        _ = builder.Property(e => e.InvoiceNumber).HasMaxLength(60);
        _ = builder.Property(e => e.InvoiceDate);
        _ = builder.Property(e => e.TotalDocument).HasPrecision(18, 2);
        _ = builder.Property(e => e.IsSigned);
        _ = builder.Property(e => e.PddAvailable);
        _ = builder.Property(e => e.Source).HasMaxLength(20);
        _ = builder.Property(e => e.SyncErrorCode).HasMaxLength(60);
        _ = builder.Property(e => e.SyncErrorDescription).HasMaxLength(500);
        _ = builder.Property(e => e.AsyncErrors).HasConversion(ArubaJsonConversions.AsyncErrorListConverter, ArubaJsonConversions.AsyncErrorListComparer);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.PassiveInvoiceId);
        _ = builder.Property(e => e.ImportError).HasMaxLength(1000);
        _ = builder.Property(e => e.XmlPath).HasMaxLength(500);
        _ = builder.Property(e => e.ZipPath).HasMaxLength(500);
        _ = builder.Property(e => e.PddPath).HasMaxLength(500);
        _ = builder.Property(e => e.ArubaCreatedAt);
        _ = builder.Property(e => e.ArubaUpdatedAt);
        _ = builder.Property(e => e.ImportedAt);
        _ = builder.Property(e => e.LastSyncedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Direction, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ArubaId });
        _ = builder.HasIndex(e => new { e.TenantId, e.SdiId });
    }
}
