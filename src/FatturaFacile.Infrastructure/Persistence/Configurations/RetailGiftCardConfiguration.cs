// <copyright file="RetailGiftCardConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="RetailGiftCard"/>. A code stays taken forever.</summary>
public sealed class RetailGiftCardConfiguration : IEntityTypeConfiguration<RetailGiftCard>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RetailGiftCard> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("retail_gift_cards");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Type).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.InitialAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Balance).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
    }
}
