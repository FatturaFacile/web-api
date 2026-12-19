// <copyright file="DmsFolderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DmsFolder"/> to the dms_folders table.</summary>
public sealed class DmsFolderConfiguration : IEntityTypeConfiguration<DmsFolder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DmsFolder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dms_folders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ParentId);
        _ = builder.Property(e => e.Name).HasMaxLength(255);
        _ = builder.Property(e => e.AccessRolesJson);
        _ = builder.HasIndex(e => e.ParentId);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
