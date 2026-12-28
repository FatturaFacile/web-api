// <copyright file="CollabTaggableConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Collaboration;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CollabTaggable"/> to "collab_taggables".</summary>
public sealed class CollabTaggableConfiguration : IEntityTypeConfiguration<CollabTaggable>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CollabTaggable> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("collab_taggables");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TagId);
        _ = builder.Property(e => e.TaggableType).HasMaxLength(CollabComment.TypeMaxLength).IsRequired();
        _ = builder.Property(e => e.TaggableId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CollabTag>().WithMany().HasForeignKey(e => e.TagId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TagId, e.TaggableType, e.TaggableId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.TaggableType, e.TaggableId });
    }
}
