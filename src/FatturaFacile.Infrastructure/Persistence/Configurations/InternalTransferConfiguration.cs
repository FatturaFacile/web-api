// <copyright file="InternalTransferConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ResponsibilityCenters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="InternalTransfer"/> to "rc_internal_transfers".</summary>
public sealed class InternalTransferConfiguration : IEntityTypeConfiguration<InternalTransfer>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InternalTransfer> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rc_internal_transfers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.FromCenterId);
        _ = builder.Property(t => t.ToCenterId);
        _ = builder.Property(t => t.TransferDate);
        _ = builder.Property(t => t.Description).HasMaxLength(255).IsRequired();
        _ = builder.Property(t => t.Quantity).HasPrecision(18, 4);
        _ = builder.Property(t => t.UnitCost).HasPrecision(18, 4);
        _ = builder.Property(t => t.PricingRule).HasMaxLength(16).IsRequired();
        _ = builder.Property(t => t.MarkupPct).HasPrecision(9, 4);
        _ = builder.Property(t => t.StandardCostAmount).HasPrecision(18, 2);
        _ = builder.Property(t => t.Amount).HasPrecision(18, 2);
        _ = builder.Property(t => t.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(t => t.Reference).HasMaxLength(120);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ResponsibilityCenter>().WithMany().HasForeignKey(t => t.FromCenterId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<ResponsibilityCenter>().WithMany().HasForeignKey(t => t.ToCenterId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(t => new { t.TenantId, t.TransferDate });
    }
}
