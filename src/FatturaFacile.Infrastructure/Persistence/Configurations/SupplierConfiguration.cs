// <copyright file="SupplierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Supplier"/> to "suppliers".
/// </summary>
public sealed class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("suppliers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.CompanyId);
        _ = builder.Property(s => s.ContactId);
        _ = builder.Property(s => s.SupplierCategoryId);
        _ = builder.Property(s => s.SupplierCode).HasMaxLength(Supplier.CodeMaxLength).IsRequired();
        _ = builder.Property(s => s.CompanyName).HasMaxLength(Supplier.NameMaxLength).IsRequired();
        _ = builder.Property(s => s.VatNumber).HasMaxLength(Supplier.IdentifierMaxLength);
        _ = builder.Property(s => s.FiscalCode).HasMaxLength(Supplier.IdentifierMaxLength);
        _ = builder.Property(s => s.Currency).HasMaxLength(Supplier.CurrencyLength).IsRequired();
        _ = builder.Property(s => s.PaymentTermsCode).HasMaxLength(Supplier.PaymentTermsCodeMaxLength);
        _ = builder.Property(s => s.Incoterms).HasMaxLength(16);
        _ = builder.Property(s => s.Status).HasMaxLength(Supplier.StatusMaxLength).IsRequired();
        _ = builder.Property(s => s.IsApprovedVendor);
        _ = builder.Property(s => s.CreditLimit).HasPrecision(18, 2);
        _ = builder.Property(s => s.Rating).HasMaxLength(1).IsRequired();
        _ = builder.Property(s => s.IsLocked);
        _ = builder.Property(s => s.Metadata).IsRequired();
        _ = builder.Property(s => s.QualificationStatus).HasMaxLength(50).IsRequired();
        _ = builder.Property(s => s.QualifiedAt);
        _ = builder.Property(s => s.QualificationReviewDate);
        _ = builder.Property(s => s.OverReceiptTolerancePercent).HasPrecision(5, 2);
        _ = builder.Property(s => s.PriceTolerancePercent).HasPrecision(5, 2);
        _ = builder.Property(s => s.RatingScore).HasPrecision(8, 2);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(s => s.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(s => s.ContactId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<SupplierCategory>().WithMany().HasForeignKey(s => s.SupplierCategoryId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(s => new { s.TenantId, s.SupplierCode });
        _ = builder.HasIndex(s => s.CompanyId);
        _ = builder.HasIndex(s => s.FiscalCode);
        _ = builder.HasIndex(s => s.VatNumber);
        _ = builder.HasIndex(s => s.Status);
    }
}
