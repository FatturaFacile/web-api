// <copyright file="PayableSupplierTermConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PayableSupplierTerm"/> to "ap_supplier_terms".
/// </summary>
public sealed class PayableSupplierTermConfiguration : IEntityTypeConfiguration<PayableSupplierTerm>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayableSupplierTerm> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ap_supplier_terms");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId).IsRequired();
        _ = builder.Property(e => e.NetDays);
        _ = builder.Property(e => e.SkontoPercentage).HasPrecision(5, 2);
        _ = builder.Property(e => e.SkontoDays);
        _ = builder.Property(e => e.Clause).HasMaxLength(255);
        _ = builder.Property(e => e.Reference).HasMaxLength(255);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.Notes);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
    }
}
