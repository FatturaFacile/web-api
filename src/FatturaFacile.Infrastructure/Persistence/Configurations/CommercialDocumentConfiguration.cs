// <copyright file="CommercialDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CommercialDocument"/> to "commercial_documents". A till sale gets at most one sale document.
/// </summary>
public sealed class CommercialDocumentConfiguration : IEntityTypeConfiguration<CommercialDocument>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CommercialDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("commercial_documents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(d => d.TenantId);
        _ = builder.Property(d => d.DocumentType).HasMaxLength(50).IsRequired();
        _ = builder.Property(d => d.FiscalYear);
        _ = builder.Property(d => d.SequentialNumber);
        _ = builder.Property(d => d.DocumentNumber).HasMaxLength(255).IsRequired();
        _ = builder.Property(d => d.IssueDate);
        _ = builder.Property(d => d.TotalNet).HasPrecision(18, 2);
        _ = builder.Property(d => d.TotalTax).HasPrecision(18, 2);
        _ = builder.Property(d => d.TotalGross).HasPrecision(18, 2);
        _ = builder.Property(d => d.GatewayStatus).HasMaxLength(30).IsRequired();

        _ = builder.Property(d => d.Gateway).HasMaxLength(30).IsRequired();
        _ = builder.Property(d => d.GatewayReference).HasMaxLength(100);
        _ = builder.Property(d => d.GatewayError).HasMaxLength(500);
        _ = builder.Property(d => d.TransmissionKey);
        _ = builder.Property(d => d.PosSaleId);
        _ = builder.Property(d => d.RelatedDocumentId);
        _ = builder.Property(d => d.PaymentMethod).HasMaxLength(30);
        _ = builder.Property(d => d.CustomerId);
        _ = builder.Property(d => d.CustomerFiscalCode).HasMaxLength(32);
        _ = builder.Property(d => d.CustomerVatNumber).HasMaxLength(32);
        _ = builder.Property(d => d.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(d => d.PosSaleId).IsUnique().HasFilter("pos_sale_id IS NOT NULL AND document_type = 'sale'");
        _ = builder.HasIndex(d => d.RelatedDocumentId);
        _ = builder.HasIndex(d => new { d.TenantId, d.IssueDate });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(d => new { d.TenantId, d.FiscalYear, d.DocumentType });
    }
}
