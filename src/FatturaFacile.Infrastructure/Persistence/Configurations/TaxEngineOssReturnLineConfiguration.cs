// <copyright file="TaxEngineOssReturnLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxEngineOssReturnLine"/> to the tax_engine_oss_return_lines table.</summary>
public sealed class TaxEngineOssReturnLineConfiguration : IEntityTypeConfiguration<TaxEngineOssReturnLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxEngineOssReturnLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tax_engine_oss_return_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.OssReturnId);
        _ = builder.Property(e => e.CountryIso2).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.TaxCategory).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.VatRateApplied).HasPrecision(6, 3);
        _ = builder.Property(e => e.TaxableBaseEur).HasPrecision(14, 2);
        _ = builder.Property(e => e.VatAmountEur).HasPrecision(14, 2);
        _ = builder.Property(e => e.InvoiceCount);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<TaxEngineOssReturn>().WithMany().HasForeignKey(e => e.OssReturnId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.OssReturnId, e.CountryIso2 });
    }
}
