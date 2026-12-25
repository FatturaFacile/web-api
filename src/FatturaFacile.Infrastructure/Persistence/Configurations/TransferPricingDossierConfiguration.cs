// <copyright file="TransferPricingDossierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TransferPricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TransferPricingDossier"/> to "tp_country_file_dossiers".</summary>
public sealed class TransferPricingDossierConfiguration : IEntityTypeConfiguration<TransferPricingDossier>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TransferPricingDossier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tp_country_file_dossiers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(d => d.TenantId);
        _ = builder.Property(d => d.RunId);
        _ = builder.Property(d => d.FiscalYear);
        _ = builder.Property(d => d.Scope).HasMaxLength(12).IsRequired();
        _ = builder.Property(d => d.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(d => d.ItCountryFileJson).IsRequired();
        _ = builder.Property(d => d.ChEstvDossierJson).IsRequired();
        _ = builder.Property(d => d.BenefitTestEvidenceJson).IsRequired();
        _ = builder.Property(d => d.Checksum).HasMaxLength(64).IsRequired();
        _ = builder.Property(d => d.GeneratedAt);
        _ = builder.Property(d => d.VerifiedBy);
        _ = builder.Property(d => d.VerifiedAt);
        _ = builder.Property(d => d.VerificationNote).HasMaxLength(2000);
        _ = builder.Property(d => d.LockedAt);
        _ = builder.Property(d => d.Version).IsConcurrencyToken();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(d => new { d.TenantId, d.FiscalYear, d.Scope });
        _ = builder.HasIndex(d => new { d.TenantId, d.RunId });
    }
}
