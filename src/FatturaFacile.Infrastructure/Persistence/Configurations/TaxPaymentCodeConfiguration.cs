// <copyright file="TaxPaymentCodeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxPayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxPaymentCode"/> to the tpc_tax_codes table.</summary>
public sealed class TaxPaymentCodeConfiguration : IEntityTypeConfiguration<TaxPaymentCode>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxPaymentCode> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tpc_tax_codes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.Section).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TaxGroup).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TranslationKey).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.PenaltyTaxCode).HasMaxLength(12);
        _ = builder.Property(e => e.InterestTaxCode).HasMaxLength(12);
        _ = builder.Property(e => e.RequiresRateazione);
        _ = builder.Property(e => e.RequiresMese);
        _ = builder.Property(e => e.RequiresAnno);
        _ = builder.Property(e => e.RequiresCodiceEnte);
        _ = builder.Property(e => e.RequiresMatricola);
        _ = builder.Property(e => e.AllowedDebit);
        _ = builder.Property(e => e.AllowedCredit);
        _ = builder.Property(e => e.IsRavvedimentoCode);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.Section, e.Code }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
