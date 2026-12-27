// <copyright file="CollabTagConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Collaboration;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CollabTag"/> to "collab_tags".</summary>
public sealed class CollabTagConfiguration : IEntityTypeConfiguration<CollabTag>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CollabTag> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("collab_tags");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(CollabTag.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.Color).HasMaxLength(CollabTag.ColorMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);

        // A deleted tag frees its name.
        _ = builder.HasIndex(e => new { e.TenantId, e.Name }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
