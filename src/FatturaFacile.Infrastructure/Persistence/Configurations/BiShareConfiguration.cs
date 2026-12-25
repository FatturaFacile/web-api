// <copyright file="BiShareConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BiShare"/>.</summary>
public sealed class BiShareConfiguration : IEntityTypeConfiguration<BiShare>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BiShare> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("bi_shares");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ResourceType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ResourceId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Permission).HasMaxLength(10).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.ResourceType, e.ResourceId });
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
