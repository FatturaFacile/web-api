// <copyright file="CompanySiteConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CompanySite"/> to "company_sites"; the code is unique per company among the live rows.</summary>
public sealed class CompanySiteConfiguration : IEntityTypeConfiguration<CompanySite>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CompanySite> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("company_sites");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.CompanyId).IsRequired();
        _ = builder.Property(s => s.Code).HasMaxLength(30).IsRequired();
        _ = builder.Property(s => s.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(s => s.SiteType).HasMaxLength(30).IsRequired();
        _ = builder.Property(s => s.AddressLine).HasMaxLength(255);
        _ = builder.Property(s => s.City).HasMaxLength(120);
        _ = builder.Property(s => s.PostalCode).HasMaxLength(20);
        _ = builder.Property(s => s.Province).HasMaxLength(10);
        _ = builder.Property(s => s.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(s => s.CostCenterId);
        _ = builder.Property(s => s.ProfitCenterId);
        _ = builder.Property(s => s.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(s => s.CompanyId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => new { s.CompanyId, s.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
