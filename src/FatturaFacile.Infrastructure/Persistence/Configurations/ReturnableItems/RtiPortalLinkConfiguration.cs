// <copyright file="RtiPortalLinkConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ReturnableItems;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ReturnableItems;

/// <summary>
/// Mapping of <see cref="RtiPortalLink"/>.
/// </summary>
public sealed class RtiPortalLinkConfiguration : IEntityTypeConfiguration<RtiPortalLink>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RtiPortalLink> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rti_portal_links");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CounterpartyType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TokenHash).HasMaxLength(64).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.TokenHash }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.CounterpartyId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
