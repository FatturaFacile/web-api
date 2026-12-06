// <copyright file="ModulePermissionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ModulePermission"/> to "module_permissions"; roles and grants are JSON array columns and the access
/// level is stored as "read" or "write".
/// </summary>
public sealed class ModulePermissionConfiguration : IEntityTypeConfiguration<ModulePermission>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ModulePermission> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("module_permissions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.Module).HasMaxLength(100).IsRequired();
        _ = builder.Property(p => p.Access)
            .HasMaxLength(10)
            .HasConversion(access => access == ModuleAccessLevel.Read ? "read" : "write", value => value == "read" ? ModuleAccessLevel.Read : ModuleAccessLevel.Write);
        _ = builder.Ignore(p => p.AllowedRoles);
        _ = builder.Ignore(p => p.Grants);
        _ = builder.Property<List<string>>("_allowedRoles")
            .HasColumnName("allowed_roles")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.Property<List<string>>("_grants")
            .HasColumnName("grants")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);

        _ = builder.HasIndex(p => new { p.Module, p.Access }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
