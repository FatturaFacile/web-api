// <copyright file="RtiDemurrageBillingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ReturnableItems;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ReturnableItems;

/// <summary>
/// Mapping of <see cref="RtiDemurrageBilling"/>.
/// </summary>
public sealed class RtiDemurrageBillingConfiguration : IEntityTypeConfiguration<RtiDemurrageBilling>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RtiDemurrageBilling> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rti_demurrage_billings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BillingNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.BillingType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.CounterpartyType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.GeneratedInvoiceNumber).HasMaxLength(60);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.Property(e => e.TaxRate).HasPrecision(6, 3);
        _ = builder.Property(e => e.TotalAmount).HasPrecision(14, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.BillingNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.CounterpartyId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
