// <copyright file="F24TaxCreditConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="F24TaxCredit"/> to the Laravel table "f24_tax_credits".</summary>
public sealed class F24TaxCreditConfiguration : IEntityTypeConfiguration<F24TaxCredit>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<F24TaxCredit> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("f24_tax_credits");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TaxCode).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.ReferenceYear).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.AvailableAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.UsedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Origin).HasMaxLength(255);
        _ = builder.Ignore(e => e.RemainingAmount);
        _ = builder.HasIndex(e => new { e.TenantId, e.TaxCode, e.ReferenceYear }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
