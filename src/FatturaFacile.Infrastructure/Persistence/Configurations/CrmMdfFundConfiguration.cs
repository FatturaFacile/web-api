// <copyright file="CrmMdfFundConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmMdfFund"/> to "crm_mdf_funds".</summary>
public sealed class CrmMdfFundConfiguration : IEntityTypeConfiguration<CrmMdfFund>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmMdfFund> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_mdf_funds");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AllocatedAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.PartnerId, e.FiscalYear }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<CrmPartner>().WithMany().HasForeignKey(e => e.PartnerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
