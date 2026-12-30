// <copyright file="AssociationNetworkLinkConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>EF Core mapping of <see cref="AssociationNetworkLink"/>.</summary>
public sealed class AssociationNetworkLinkConfiguration : IEntityTypeConfiguration<AssociationNetworkLink>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationNetworkLink> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_network_links");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.ParentTenantId }).IsUnique();
        _ = builder.HasIndex(e => new { e.ParentTenantId, e.Status });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.ParentTenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
