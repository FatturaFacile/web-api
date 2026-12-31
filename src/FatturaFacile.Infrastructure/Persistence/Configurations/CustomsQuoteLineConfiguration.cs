// <copyright file="CustomsQuoteLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsQuoteLine"/> to the customs_quote_lines table.</summary>
public sealed class CustomsQuoteLineConfiguration : IEntityTypeConfiguration<CustomsQuoteLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsQuoteLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_quote_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.QuoteId);
        _ = builder.Property(e => e.LineNumber);
        _ = builder.Property(e => e.Description).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(12, 3);
        _ = builder.Property(e => e.UnitPrice).HasPrecision(14, 4);
        _ = builder.Property(e => e.LineTotal).HasPrecision(14, 2);
        _ = builder.HasOne<CustomsQuote>().WithMany().HasForeignKey(e => e.QuoteId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.QuoteId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
