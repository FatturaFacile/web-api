// <copyright file="EnasarcoAnnualLimitConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.Fiscal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EnasarcoAnnualLimit"/> to the Laravel table "enasarco_annual_limits".
/// </summary>
public sealed class EnasarcoAnnualLimitConfiguration : IEntityTypeConfiguration<EnasarcoAnnualLimit>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EnasarcoAnnualLimit> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("enasarco_annual_limits");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Rate).HasPrecision(5, 2);
        _ = builder.Property(e => e.AnnualMinimum).HasPrecision(15, 2);
        _ = builder.Property(e => e.AnnualMaximumCommission).HasPrecision(15, 2);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Year }).IsUnique();
        _ = builder.HasIndex(e => e.Year);
    }
}
