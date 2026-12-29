// <copyright file="AssociationDeliveryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>EF Core mapping of <see cref="AssociationDelivery"/>.</summary>
public sealed class AssociationDeliveryConfiguration : IEntityTypeConfiguration<AssociationDelivery>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationDelivery> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_deliveries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.SubjectType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Channel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Driver).HasMaxLength(40);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ProviderReference).HasMaxLength(255);
        _ = builder.Property(e => e.Error).HasMaxLength(1000);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.SubjectId });
    }
}
