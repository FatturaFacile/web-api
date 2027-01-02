// <copyright file="SelfBillingSourceLinkConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps sp_self_billing_source_links.</summary>
public sealed class SelfBillingSourceLinkConfiguration : IEntityTypeConfiguration<SelfBillingSourceLink>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SelfBillingSourceLink> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_self_billing_source_links");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RunId);
        _ = builder.Property(e => e.SourceKind).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SourceId);
        _ = builder.HasIndex(e => new { e.TenantId, e.SourceKind, e.SourceId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.RunId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
