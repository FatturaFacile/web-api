// <copyright file="RtiDemurrageBillingLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ReturnableItems;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ReturnableItems;

/// <summary>
/// Mapping of <see cref="RtiDemurrageBillingLine"/>.
/// </summary>
public sealed class RtiDemurrageBillingLineConfiguration : IEntityTypeConfiguration<RtiDemurrageBillingLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RtiDemurrageBillingLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rti_demurrage_billing_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Description).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.DailyRate).HasPrecision(12, 4);
        _ = builder.Property(e => e.Quantity).HasPrecision(14, 3);
        _ = builder.Property(e => e.LineTotal).HasPrecision(14, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.BillingId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
