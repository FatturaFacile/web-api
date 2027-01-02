// <copyright file="SelfBillingEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps sp_self_billing_events.</summary>
public sealed class SelfBillingEventConfiguration : IEntityTypeConfiguration<SelfBillingEvent>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SelfBillingEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_self_billing_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SubjectType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SubjectId);
        _ = builder.Property(e => e.Action).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.FromStatus).HasMaxLength(20);
        _ = builder.Property(e => e.ToStatus).HasMaxLength(20);
        _ = builder.Property(e => e.ActorId);
        _ = builder.Property(e => e.ActorType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Payload);
        _ = builder.HasIndex(e => new { e.TenantId, e.SubjectType, e.SubjectId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
