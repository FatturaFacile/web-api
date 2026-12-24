// <copyright file="TaxSwissAuthorityRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxPayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxSwissAuthorityRule"/> to the tpc_swiss_authority_rules table.</summary>
public sealed class TaxSwissAuthorityRuleConfiguration : IEntityTypeConfiguration<TaxSwissAuthorityRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxSwissAuthorityRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tpc_swiss_authority_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TaxYearFrom);
        _ = builder.Property(e => e.TaxYearTo);
        _ = builder.Property(e => e.GraceDays);
        _ = builder.Property(e => e.DayBasis);
        _ = builder.Property(e => e.AuthorityLevel).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.CantonCode).HasMaxLength(2);
        _ = builder.Property(e => e.VatMethod).HasMaxLength(40);
        _ = builder.Property(e => e.DueDates).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.RemunerativeRate).HasPrecision(8, 4);
        _ = builder.Property(e => e.DefaultRate).HasPrecision(8, 4);
        _ = builder.Property(e => e.ProfitTaxRate).HasPrecision(8, 4);
        _ = builder.Property(e => e.CapitalTaxPermille).HasPrecision(8, 4);
        _ = builder.HasIndex(e => new { e.AuthorityLevel, e.TaxYearFrom });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
