// <copyright file="SupplierContractConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of the supplier contracts and framework agreements.
/// </summary>
public sealed class SupplierContractConfiguration : IEntityTypeConfiguration<SupplierContract>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierContract> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("supplier_contracts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.CompanyId);
        _ = builder.Property(c => c.SupplierId).IsRequired();
        _ = builder.Property(c => c.ContractNumber).HasMaxLength(SupplierContract.NumberMaxLength).IsRequired();
        _ = builder.Property(c => c.Title).HasMaxLength(SupplierContract.TitleMaxLength).IsRequired();
        _ = builder.Property(c => c.ContractType).HasMaxLength(50).IsRequired();
        _ = builder.Property(c => c.TotalCommittedAmount).HasPrecision(18, 2);
        _ = builder.Property(c => c.ConsumedAmount).HasPrecision(18, 2);
        _ = builder.Property(c => c.MinimumSpendAmount).HasPrecision(18, 2);
        _ = builder.Property(c => c.AlertThresholdPercent).HasPrecision(5, 2);
        _ = builder.Property(c => c.Currency).HasMaxLength(SupplierContract.CurrencyLength).IsRequired();
        _ = builder.Property(c => c.StartsAt);
        _ = builder.Property(c => c.EndsAt);
        _ = builder.Property(c => c.PaymentTermsCode).HasMaxLength(SupplierContract.PaymentTermsCodeMaxLength);
        _ = builder.Property(c => c.Incoterms).HasMaxLength(16);
        _ = builder.Property(c => c.Status).HasMaxLength(50).IsRequired();
        _ = builder.Property(c => c.IsLocked);
        _ = builder.Property(c => c.AutoRenew);
        _ = builder.Property(c => c.NoticePeriodDays);
        _ = builder.Property(c => c.RenewalTermMonths);
        _ = builder.Property(c => c.AlertDaysBefore);
        _ = builder.Property(c => c.NoticeDeadline);
        _ = builder.Property(c => c.NoticeGivenAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(c => c.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Supplier>().WithMany().HasForeignKey(c => c.SupplierId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(c => new { c.TenantId, c.ContractNumber });
        _ = builder.HasIndex(c => new { c.SupplierId, c.Status });
        _ = builder.HasIndex(c => c.EndsAt);
        _ = builder.HasIndex(c => c.CompanyId);
    }
}
