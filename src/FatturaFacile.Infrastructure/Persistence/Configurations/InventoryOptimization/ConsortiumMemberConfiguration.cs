// <copyright file="ConsortiumMemberConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.InventoryOptimization;

/// <summary>Mapping of <see cref="ConsortiumMember"/>.</summary>
public sealed class ConsortiumMemberConfiguration : IEntityTypeConfiguration<ConsortiumMember>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsortiumMember> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchasing_consortium_members");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SharePct).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.ConsortiumId, e.MemberTenantId }).IsUnique();
        _ = builder.HasIndex(e => e.MemberTenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
