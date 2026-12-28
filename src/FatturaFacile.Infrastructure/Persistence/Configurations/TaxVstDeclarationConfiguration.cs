// <copyright file="TaxVstDeclarationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxPayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxVstDeclaration"/> to the tpc_vst_declarations table.</summary>
public sealed class TaxVstDeclarationConfiguration : IEntityTypeConfiguration<TaxVstDeclaration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxVstDeclaration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tpc_vst_declarations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TaxYear);
        _ = builder.Property(e => e.ResolutionDate);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.PaymentDeadline);
        _ = builder.Property(e => e.DeclaredAt);
        _ = builder.Property(e => e.PaidOn);
        _ = builder.Property(e => e.FormData);
        _ = builder.Property(e => e.FormCode).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.BenefitType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.BeneficiaryName).HasMaxLength(190);
        _ = builder.Property(e => e.BeneficiaryCountry).HasMaxLength(2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PaymentReference).HasMaxLength(80);
        _ = builder.Property(e => e.Notes).HasMaxLength(255);
        _ = builder.Property(e => e.GrossAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.TaxAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.NetAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.PaidAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.RatePercent).HasPrecision(6, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.PaymentDeadline });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
