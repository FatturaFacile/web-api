// <copyright file="CustomsQuoteConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsQuote"/> to the customs_quotes table.</summary>
public sealed class CustomsQuoteConfiguration : IEntityTypeConfiguration<CustomsQuote>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsQuote> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_quotes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DossierId);
        _ = builder.Property(e => e.QuoteNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.IsSpot);
        _ = builder.Property(e => e.TariffGridId);
        _ = builder.Property(e => e.DiscountPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.TotalAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ValidUntil);
        _ = builder.HasOne<CustomsDossier>().WithMany().HasForeignKey(e => e.DossierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CustomsTariffGrid>().WithMany().HasForeignKey(e => e.TariffGridId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.QuoteNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.DossierId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
