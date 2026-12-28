// <copyright file="TaxProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Beekeeping;

/// <summary>Maps <see cref="TaxProfile"/> to the bee_tax_profiles table.</summary>
public sealed class TaxProfileConfiguration : IEntityTypeConfiguration<TaxProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bee_tax_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Regime).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.CompensationOverridesJson).HasColumnName("compensation_overrides");
        _ = builder.Property(e => e.AnnualTurnover).HasPrecision(12, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Country }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
