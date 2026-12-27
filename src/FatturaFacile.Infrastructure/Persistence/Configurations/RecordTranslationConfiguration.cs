// <copyright file="RecordTranslationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="RecordTranslation"/>.</summary>
public sealed class RecordTranslationConfiguration : IEntityTypeConfiguration<RecordTranslation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RecordTranslation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("record_translations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Resource).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.RecordId).IsRequired();
        _ = builder.Property(e => e.Locale).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Field).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Value).HasMaxLength(5000).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Resource, e.RecordId, e.Locale, e.Field }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
