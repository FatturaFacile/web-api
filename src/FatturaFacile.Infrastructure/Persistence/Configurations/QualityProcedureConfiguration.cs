// <copyright file="QualityProcedureConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityProcedure"/>.</summary>
public sealed class QualityProcedureConfiguration : IEntityTypeConfiguration<QualityProcedure>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QualityProcedure> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_procedures");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Version);
        _ = builder.Property(e => e.Title).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(4000);
        _ = builder.Property(e => e.OwnerId);
        _ = builder.Property(e => e.AuthorId);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.EffectiveDate);
        _ = builder.Property(e => e.ReviewDueDate);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.RejectedAt);
        _ = builder.Property(e => e.RejectedBy);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code, e.Version }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
