// <copyright file="TranslationEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TranslationEntry"/> to "translations".
/// </summary>
public sealed class TranslationEntryConfiguration : IEntityTypeConfiguration<TranslationEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TranslationEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("translations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.Locale).HasMaxLength(10).IsRequired();
        _ = builder.Property(t => t.Group).HasMaxLength(100).IsRequired();
        _ = builder.Property(t => t.Key).HasMaxLength(255).IsRequired();
        _ = builder.Property(t => t.Value).IsRequired();
        _ = builder.Property(t => t.IsLocked);
        _ = builder.Property(t => t.IsDeprecated);
        _ = builder.Property(t => t.ModuleScope).HasMaxLength(100);
        _ = builder.Ignore(t => t.QualifiedKey);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(t => new { t.TenantId, t.Locale, t.Group, t.Key }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(t => new { t.Locale, t.Group });
    }
}
