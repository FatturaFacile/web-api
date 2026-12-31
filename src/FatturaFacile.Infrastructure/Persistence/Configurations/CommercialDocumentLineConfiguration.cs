// <copyright file="CommercialDocumentLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="CommercialDocumentLine"/>.</summary>
public sealed class CommercialDocumentLineConfiguration : IEntityTypeConfiguration<CommercialDocumentLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CommercialDocumentLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("commercial_document_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CommercialDocumentId);
        _ = builder.Property(e => e.SourceLineId);
        _ = builder.Property(e => e.Description).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(15, 4);
        _ = builder.Property(e => e.UnitPrice).HasPrecision(15, 4);
        _ = builder.Property(e => e.TaxRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.VatNature).HasMaxLength(10);
        _ = builder.Property(e => e.NetAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.TaxAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.GrossAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Position);
        _ = builder.HasOne<CommercialDocument>().WithMany().HasForeignKey(e => e.CommercialDocumentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.SourceLineId);
    }
}
