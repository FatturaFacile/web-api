// <copyright file="WarrantyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Warranty"/> to "returns_warranties". The product, the customer and the invoice have no foreign keys, as the
/// other cross-module references of the migration.
/// </summary>
public sealed class WarrantyConfiguration : IEntityTypeConfiguration<Warranty>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Warranty> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("returns_warranties");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(w => w.TenantId);
        _ = builder.Property(w => w.ProductId);
        _ = builder.Property(w => w.ContactId);
        _ = builder.Property(w => w.InvoiceId);
        _ = builder.Property(w => w.SerialNumber).HasMaxLength(Warranty.IdentifierMaxLength);
        _ = builder.Property(w => w.LotNumber).HasMaxLength(Warranty.IdentifierMaxLength);
        _ = builder.Property(w => w.StartsOn);
        _ = builder.Property(w => w.EndsOn);
        _ = builder.Property(w => w.CoverageType).HasMaxLength(16).IsRequired();
        _ = builder.Property(w => w.CoverageTerms).HasMaxLength(Warranty.TextMaxLength);
        _ = builder.Property(w => w.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(w => w.VoidReason).HasMaxLength(Warranty.TextMaxLength);
        _ = builder.Ignore(w => w.IsVoid);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(w => w.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(w => new { w.TenantId, w.ProductId, w.SerialNumber });
        _ = builder.HasIndex(w => new { w.TenantId, w.ContactId });
        _ = builder.HasIndex(w => new { w.TenantId, w.Status, w.EndsOn });
    }
}
