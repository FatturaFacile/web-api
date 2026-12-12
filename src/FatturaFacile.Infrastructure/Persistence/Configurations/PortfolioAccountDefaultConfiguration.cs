// <copyright file="PortfolioAccountDefaultConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PortfolioAccountDefault"/> to the Laravel table "portfolio_account_defaults".
/// </summary>
public sealed class PortfolioAccountDefaultConfiguration : IEntityTypeConfiguration<PortfolioAccountDefault>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PortfolioAccountDefault> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("portfolio_account_defaults");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Role).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.AccountCode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.AccountName).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.AccountType).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.NormalBalance).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Role }).IsUnique();
    }
}
