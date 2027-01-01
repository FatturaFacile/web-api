// <copyright file="CrmAccountConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmAccount"/> to "crm_accounts".</summary>
public sealed class CrmAccountConfiguration : IEntityTypeConfiguration<CrmAccount>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmAccount> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_accounts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AccountNumber).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Industry).HasMaxLength(100);
        _ = builder.Property(e => e.Tier).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Website).HasMaxLength(255);
        _ = builder.Property(e => e.ChurnRisk).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LifecycleStage).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Tags).HasMaxLength(4000);
        _ = builder.Property(e => e.AnnualRevenue).HasPrecision(18, 2);
        _ = builder.Property(e => e.CustomerHealthIndex).HasPrecision(5, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Name });
        _ = builder.HasIndex(e => new { e.TenantId, e.ContactId });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.AccountNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.Property(e => e.TerritorySource).HasMaxLength(10);
        _ = builder.HasIndex(e => new { e.TenantId, e.TerritoryId });
        _ = builder.HasOne<CrmSalesTerritory>().WithMany().HasForeignKey(e => e.TerritoryId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.ContactId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<CrmAccount>().WithMany().HasForeignKey(e => e.ParentAccountId).OnDelete(DeleteBehavior.SetNull);
    }
}
