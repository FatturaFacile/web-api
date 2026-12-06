// <copyright file="BlanketAgreementLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="BlanketAgreementLine"/> to "blanket_agreement_lines". The lines go with their agreement and the product has
/// no foreign key (the catalog slice owns it).
/// </summary>
public sealed class BlanketAgreementLineConfiguration : IEntityTypeConfiguration<BlanketAgreementLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BlanketAgreementLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("blanket_agreement_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.BlanketAgreementId).IsRequired();
        _ = builder.Property(l => l.LineNumber);
        _ = builder.Property(l => l.ProductId);
        _ = builder.Property(l => l.Description).HasMaxLength(BlanketAgreementLine.DescriptionMaxLength).IsRequired();
        _ = builder.Property(l => l.UnitOfMeasure).HasMaxLength(BlanketAgreementLine.UomMaxLength).IsRequired();
        _ = builder.Property(l => l.TargetQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.CalledOffQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.DeliveredQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(l => l.DiscountPercent).HasPrecision(18, 4);
        _ = builder.Property(l => l.TaxRate).HasPrecision(18, 4);
        _ = builder.Property(l => l.TargetAmount).HasPrecision(18, 4);
        _ = builder.Property(l => l.CalledOffAmount).HasPrecision(18, 4);
        _ = builder.Property(l => l.DeliverySchedule);
        _ = builder.Ignore(l => l.NetUnitPrice);
        _ = builder.Ignore(l => l.RemainingQuantity);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<BlanketAgreement>().WithMany().HasForeignKey(l => l.BlanketAgreementId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => l.BlanketAgreementId);
    }
}
