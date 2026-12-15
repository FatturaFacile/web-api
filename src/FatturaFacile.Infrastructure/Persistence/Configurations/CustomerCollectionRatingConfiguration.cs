// <copyright file="CustomerCollectionRatingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollectionRemittances;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomerCollectionRating"/> to the Laravel table "customer_collection_ratings".</summary>
public sealed class CustomerCollectionRatingConfiguration : IEntityTypeConfiguration<CustomerCollectionRating>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomerCollectionRating> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customer_collection_ratings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.Score);
        _ = builder.Property(e => e.UnpaidCount);
        _ = builder.Property(e => e.UnpaidTotalAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.RiskStatus).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.LastUnpaidAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId }).IsUnique();
    }
}
