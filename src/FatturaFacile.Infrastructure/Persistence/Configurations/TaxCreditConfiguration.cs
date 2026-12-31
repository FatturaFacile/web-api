// <copyright file="TaxCreditConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxPayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxCredit"/> to the tpc_tax_credits table.</summary>
public sealed class TaxCreditConfiguration : IEntityTypeConfiguration<TaxCredit>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxCredit> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tpc_tax_credits");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TaxCode).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.CreditType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.CreditYear);
        _ = builder.Property(e => e.Description).HasMaxLength(160);
        _ = builder.Property(e => e.OriginalAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.UsedAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.AvailableFrom);
        _ = builder.Property(e => e.ExpiresOn);
        _ = builder.Property(e => e.Source).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.TaxCode, e.CreditYear });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
