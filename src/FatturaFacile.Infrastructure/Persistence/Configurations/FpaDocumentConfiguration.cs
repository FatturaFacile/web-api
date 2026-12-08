// <copyright file="FpaDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="FpaDocument"/> to the Laravel table "fpa_documents".
/// </summary>
public sealed class FpaDocumentConfiguration : IEntityTypeConfiguration<FpaDocument>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FpaDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fpa_documents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.PassiveInvoiceId);
        _ = builder.Property(e => e.ParentFpaDocumentId);
        _ = builder.Property(e => e.Direction).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.FormatTransmission).HasMaxLength(5).IsRequired();
        _ = builder.Property(e => e.DocumentType).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(FpaDocument.NumberMaxLength);
        _ = builder.Property(e => e.DocumentDate);
        _ = builder.Property(e => e.SdiIdentifier).HasMaxLength(64);
        _ = builder.Property(e => e.FileName).HasMaxLength(FpaDocument.TextMaxLength);
        _ = builder.Property(e => e.TransmissionProgressive).HasMaxLength(10);
        _ = builder.Property(e => e.RecipientCode).HasMaxLength(7);
        _ = builder.Property(e => e.RecipientPec).HasMaxLength(FpaDocument.TextMaxLength);
        _ = builder.Property(e => e.Status).HasMaxLength(FpaDocument.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.XmlStoragePath).HasMaxLength(512);
        _ = builder.Property(e => e.SignedStoragePath).HasMaxLength(FpaDocument.TextMaxLength);
        _ = builder.Property(e => e.Sha256Hash).HasColumnName("sha256_hash").HasMaxLength(64);
        _ = builder.Property(e => e.ValidationErrors);
        _ = builder.Property(e => e.TransmittedAt);
        _ = builder.Property(e => e.RejectedAt);
        _ = builder.Property(e => e.ResubmissionDeadlineAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(e => e.InvoiceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<PassiveInvoice>().WithMany().HasForeignKey(e => e.PassiveInvoiceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<FpaDocument>().WithMany().HasForeignKey(e => e.ParentFpaDocumentId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.SdiIdentifier }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.Direction });
        _ = builder.HasIndex(e => e.InvoiceId);
        _ = builder.HasIndex(e => new { e.TenantId, e.DocumentNumber, e.DocumentDate });
    }
}
