// <copyright file="DmsTagConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DmsTag"/> to the dms_tags table.</summary>
public sealed class DmsTagConfiguration : IEntityTypeConfiguration<DmsTag>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DmsTag> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dms_tags");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(80);
        _ = builder.Property(e => e.Color).HasMaxLength(20);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
