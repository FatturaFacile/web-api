// <copyright file="RmaPolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.RmaEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RmaPolicy"/> to the table "rma_engine_policies".
/// </summary>
public sealed class RmaPolicyConfiguration : IEntityTypeConfiguration<RmaPolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RmaPolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rma_engine_policies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.LegalEntityId);
        _ = builder.Property(p => p.FiscalCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(p => p.ReturnWindowDays);
        _ = builder.Property(p => p.WarrantyMonths);
        _ = builder.Property(p => p.RestockingFeePercent).HasPrecision(5, 2);
        _ = builder.Property(p => p.DefaultCarrierCode).HasMaxLength(RmaEngineCarriers.CodeMaxLength);
        _ = builder.Property(p => p.RequireLotMatch);
        _ = builder.Property(p => p.IsActive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => new { p.TenantId, p.LegalEntityId });
    }
}
