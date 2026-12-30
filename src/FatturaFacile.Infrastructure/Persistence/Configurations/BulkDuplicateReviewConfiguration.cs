// <copyright file="BulkDuplicateReviewConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BulkDuplicateReview"/>.</summary>
public sealed class BulkDuplicateReviewConfiguration : IEntityTypeConfiguration<BulkDuplicateReview>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BulkDuplicateReview> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("bulk_duplicate_reviews");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EntityType).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.MatchKey).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.PayloadJson).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.HasIndex(e => new { e.BulkOperationId, e.Status });
        _ = builder.HasOne<BulkOperation>().WithMany().HasForeignKey(e => e.BulkOperationId).OnDelete(DeleteBehavior.Cascade);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
