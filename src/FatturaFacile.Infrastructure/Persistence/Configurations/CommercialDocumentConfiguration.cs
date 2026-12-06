// <copyright file="CommercialDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CommercialDocument"/> to "commercial_documents". The point-of-sale and related-document links are not
/// mapped: the fiscal retail module owns them.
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

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(d => new { d.TenantId, d.FiscalYear, d.DocumentType });
    }
}
