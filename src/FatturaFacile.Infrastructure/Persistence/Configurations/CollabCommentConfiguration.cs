// <copyright file="CollabCommentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Collaboration;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CollabComment"/> to "collab_comments".</summary>
public sealed class CollabCommentConfiguration : IEntityTypeConfiguration<CollabComment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CollabComment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("collab_comments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CommentableType).HasMaxLength(CollabComment.TypeMaxLength).IsRequired();
        _ = builder.Property(e => e.CommentableId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Body).HasMaxLength(CollabComment.BodyMaxLength).IsRequired();
        _ = builder.Property(e => e.MentionedUserIds)
            .HasColumnName("mentioned_user_ids")
            .HasConversion(
                ids => JsonSerializer.Serialize(ids, JsonSerializerOptions.Default),
                json => JsonSerializer.Deserialize<List<Guid>>(json, JsonSerializerOptions.Default) ?? new List<Guid>(),
                new ValueComparer<IList<Guid>>(
                    (left, right) => left!.SequenceEqual(right!),
                    ids => ids.Aggregate(0, (hash, id) => HashCode.Combine(hash, id)),
                    ids => ids.ToList()));
        _ = builder.Property(e => e.EditedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CommentableType, e.CommentableId });
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId });
    }
}
