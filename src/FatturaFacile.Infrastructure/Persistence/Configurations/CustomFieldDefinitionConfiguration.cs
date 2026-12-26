// <copyright file="CustomFieldDefinitionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomFieldDefinition"/>.</summary>
public sealed class CustomFieldDefinitionConfiguration : IEntityTypeConfiguration<CustomFieldDefinition>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomFieldDefinition> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("custom_field_definitions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EntityType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Key).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Label).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.Type).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ConfigJson);
        _ = builder.Property(e => e.DefaultValueJson);
        _ = builder.Property(e => e.IsRequired);
        _ = builder.Property(e => e.RequiredRuleJson);
        _ = builder.Property(e => e.VisibilityRuleJson);
        _ = builder.Property(e => e.TabKey).HasMaxLength(64);
        _ = builder.Property(e => e.SectionKey).HasMaxLength(64);
        _ = builder.Property(e => e.Position);
        _ = builder.Property(e => e.GridSpan);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.ShowInGrid);
        _ = builder.HasIndex(e => new { e.TenantId, e.EntityType, e.Key }).IsUnique();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
