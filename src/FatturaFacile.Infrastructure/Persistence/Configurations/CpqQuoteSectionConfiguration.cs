// <copyright file="CpqQuoteSectionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Quoting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CpqQuoteSection"/> to "cpq_quote_sections". The sections go with their quote revision.
/// </summary>
public sealed class CpqQuoteSectionConfiguration : IEntityTypeConfiguration<CpqQuoteSection>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CpqQuoteSection> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cpq_quote_sections");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.QuoteId);
        _ = builder.Property(s => s.OriginId);
        _ = builder.Property(s => s.Title).HasMaxLength(CpqQuoteSection.TitleMaxLength).IsRequired();
        _ = builder.Property(s => s.Description);
        _ = builder.Property(s => s.PageBreakBefore);
        _ = builder.Property(s => s.DiscountPercent).HasPrecision(7, 4);
        _ = builder.Property(s => s.SortOrder);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CpqQuote>().WithMany().HasForeignKey(s => s.QuoteId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => new { s.TenantId, s.QuoteId, s.SortOrder });
    }
}
