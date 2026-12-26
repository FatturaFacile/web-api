// <copyright file="CustomFieldValueConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomFieldValue"/>.</summary>
public sealed class CustomFieldValueConfiguration : IEntityTypeConfiguration<CustomFieldValue>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomFieldValue> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("custom_field_values");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EntityType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.RecordId);
        _ = builder.Property(e => e.FieldKey).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.ValueJson).IsRequired();
        _ = builder.Property(e => e.TextValue);
        _ = builder.Property(e => e.NumberValue);
        _ = builder.HasIndex(e => new { e.TenantId, e.EntityType, e.RecordId, e.FieldKey }).IsUnique();
        _ = builder.HasIndex(e => new { e.EntityType, e.FieldKey, e.RecordId });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
