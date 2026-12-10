// <copyright file="ShippingCarrierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ShippingCarrier"/> to "shipping_carriers".
/// </summary>
public sealed class ShippingCarrierConfiguration : IEntityTypeConfiguration<ShippingCarrier>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ShippingCarrier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("shipping_carriers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.Code).HasMaxLength(ShippingCarrier.CodeMaxLength).IsRequired();
        _ = builder.Property(c => c.Name).HasMaxLength(ShippingCarrier.NameMaxLength).IsRequired();
        _ = builder.Property(c => c.Driver).HasMaxLength(ShippingCarrier.DriverMaxLength).IsRequired();
        _ = builder.Property(c => c.ContractNumber).HasMaxLength(ShippingCarrier.ContractNumberMaxLength);
        _ = builder.Property(c => c.TrackingUrlTemplate).HasMaxLength(ShippingCarrier.TrackingUrlMaxLength);
        _ = builder.Property(c => c.IsActive);
        _ = builder.Property(c => c.CredentialsProtected);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.TenantId, c.Code }).IsUnique();
    }
}
