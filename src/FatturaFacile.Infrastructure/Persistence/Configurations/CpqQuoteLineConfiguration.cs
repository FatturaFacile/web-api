// <copyright file="CpqQuoteLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Quoting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CpqQuoteLine"/> to "cpq_quote_lines". The lines go with their quote revision.
/// </summary>
public sealed class CpqQuoteLineConfiguration : IEntityTypeConfiguration<CpqQuoteLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CpqQuoteLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cpq_quote_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.QuoteId);
        _ = builder.Property(l => l.SectionId);
        _ = builder.Property(l => l.OriginId);
        _ = builder.Property(l => l.LineType).HasMaxLength(32).IsRequired();
        _ = builder.Property(l => l.Description).HasMaxLength(CpqQuoteLine.DescriptionMaxLength).IsRequired();
        _ = builder.Property(l => l.SelectionMode).HasMaxLength(24).IsRequired();
        _ = builder.Property(l => l.AlternativeGroup).HasMaxLength(64);
        _ = builder.Property(l => l.IsDefaultSelected);
        _ = builder.Property(l => l.ProductId);
        _ = builder.Property(l => l.Sku).HasMaxLength(64);
        _ = builder.Property(l => l.LongDescription);
        _ = builder.Property(l => l.Uom).HasMaxLength(16);
        _ = builder.Property(l => l.ResourceRole).HasMaxLength(120);
        _ = builder.Property(l => l.Quantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(l => l.UnitCost).HasPrecision(18, 4);
        _ = builder.Property(l => l.DiscountPercent).HasPrecision(7, 4);
        _ = builder.Property(l => l.DiscountFixed).HasPrecision(18, 4);
        _ = builder.Property(l => l.TierPrices);
        _ = builder.Property(l => l.TaxRate).HasPrecision(7, 4);
        _ = builder.Property(l => l.SortOrder);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CpqQuote>().WithMany().HasForeignKey(l => l.QuoteId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.TenantId, l.QuoteId, l.SortOrder });
        _ = builder.HasIndex(l => l.SectionId);
    }
}
