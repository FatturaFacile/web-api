// <copyright file="FxAccountMappingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxAccountMapping"/> to the Laravel table "fxh_account_mappings".</summary>
public sealed class FxAccountMappingConfiguration : IEntityTypeConfiguration<FxAccountMapping>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxAccountMapping> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_account_mappings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Role).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.AccountId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Role }).IsUnique();
    }
}
