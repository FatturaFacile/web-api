// <copyright file="TaxEngineOssReturnConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxEngineOssReturn"/> to the tax_engine_oss_returns table.</summary>
public sealed class TaxEngineOssReturnConfiguration : IEntityTypeConfiguration<TaxEngineOssReturn>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxEngineOssReturn> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tax_engine_oss_returns");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RegimeType).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.QuarterPeriod).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.PeriodStartDate);
        _ = builder.Property(e => e.PeriodEndDate);
        _ = builder.Property(e => e.MemberStateOfIdentification).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.TotalTaxableBaseEur).HasPrecision(14, 2);
        _ = builder.Property(e => e.TotalOssVatPayableEur).HasPrecision(14, 2);
        _ = builder.Property(e => e.TransactionCount);
        _ = builder.Property(e => e.ExportedXmlFileId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.RegimeType, e.QuarterPeriod }).IsUnique();
    }
}
