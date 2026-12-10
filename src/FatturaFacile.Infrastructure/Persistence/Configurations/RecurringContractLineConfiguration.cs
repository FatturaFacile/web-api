// <copyright file="RecurringContractLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.RecurringContracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RecurringContractLine"/> to the Laravel table "recurring_contract_lines". The product and the VAT code have no
/// foreign key (their slices own those tables).
/// </summary>
public sealed class RecurringContractLineConfiguration : IEntityTypeConfiguration<RecurringContractLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RecurringContractLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("recurring_contract_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.RecurringContractId).IsRequired();
        _ = builder.Property(l => l.ProductId);
        _ = builder.Property(l => l.SortOrder);
        _ = builder.Property(l => l.Description).HasMaxLength(RecurringContractLine.DescriptionMaxLength).IsRequired();
        _ = builder.Property(l => l.Quantity).HasPrecision(15, 4);
        _ = builder.Property(l => l.UnitPrice).HasPrecision(15, 4);
        _ = builder.Property(l => l.DiscountPercent).HasPrecision(5, 2);
        _ = builder.Property(l => l.VatRateId);
        _ = builder.Property(l => l.TaxRate).HasPrecision(5, 2);
        _ = builder.Property(l => l.ProrationMode).HasMaxLength(32).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RecurringContract>().WithMany().HasForeignKey(l => l.RecurringContractId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.TenantId, l.RecurringContractId });
    }
}
