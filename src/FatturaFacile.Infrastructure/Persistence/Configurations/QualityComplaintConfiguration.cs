// <copyright file="QualityComplaintConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityComplaint"/>.</summary>
public sealed class QualityComplaintConfiguration : IEntityTypeConfiguration<QualityComplaint>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QualityComplaint> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_complaints");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Number).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.CustomerName).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.ReceivedAt);
        _ = builder.Property(e => e.Channel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Reference).HasMaxLength(120);
        _ = builder.Property(e => e.ProductDescription).HasMaxLength(190);
        _ = builder.Property(e => e.Description).HasMaxLength(4000).IsRequired();
        _ = builder.Property(e => e.Severity).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.OwnerId);
        _ = builder.Property(e => e.RootCause).HasMaxLength(4000);
        _ = builder.Property(e => e.NonconformityId);
        _ = builder.Property(e => e.CapaActionId);
        _ = builder.Property(e => e.ReplyText).HasMaxLength(8000);
        _ = builder.Property(e => e.RepliedAt);
        _ = builder.Property(e => e.RepliedBy);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.ClosedBy);
        _ = builder.Property(e => e.ClosureNotes).HasMaxLength(4000);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
