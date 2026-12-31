// <copyright file="TaxLegalInterestRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxPayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxLegalInterestRate"/> to the tpc_legal_interest_rates table.</summary>
public sealed class TaxLegalInterestRateConfiguration : IEntityTypeConfiguration<TaxLegalInterestRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxLegalInterestRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tpc_legal_interest_rates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.AnnualPercent).HasPrecision(6, 4);
        _ = builder.Property(e => e.LegalReference).HasMaxLength(120).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.ValidFrom }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
