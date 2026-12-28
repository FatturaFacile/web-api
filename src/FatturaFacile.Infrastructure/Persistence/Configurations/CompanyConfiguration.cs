// <copyright file="CompanyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Company"/> to "companies"; the code is unique per tenant among the live rows.
/// </summary>
public sealed class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("companies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.ParentCompanyId);
        _ = builder.Property(c => c.Code).HasMaxLength(50).IsRequired();
        _ = builder.Property(c => c.LegalName).HasMaxLength(255).IsRequired();
        _ = builder.Property(c => c.TradeName).HasMaxLength(255);
        _ = builder.Property(c => c.VatNumber).HasMaxLength(30);
        _ = builder.Property(c => c.TaxCode).HasMaxLength(30);
        _ = builder.Property(c => c.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(c => c.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(c => c.IsActive);
        _ = builder.Property(c => c.ConsolidationMethod).HasMaxLength(20).IsRequired();
        _ = builder.Property(c => c.OwnershipPercentage).HasPrecision(5, 2);
        _ = builder.Property(c => c.SharesMasterData);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(c => c.ParentCompanyId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(c => new { c.TenantId, c.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
