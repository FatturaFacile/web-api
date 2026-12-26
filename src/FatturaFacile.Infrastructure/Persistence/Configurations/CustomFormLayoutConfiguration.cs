// <copyright file="CustomFormLayoutConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomFormLayout"/>.</summary>
public sealed class CustomFormLayoutConfiguration : IEntityTypeConfiguration<CustomFormLayout>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomFormLayout> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("custom_form_layouts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EntityType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.LayoutJson).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.EntityType }).IsUnique();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
