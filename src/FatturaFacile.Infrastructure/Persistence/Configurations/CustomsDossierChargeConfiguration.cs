// <copyright file="CustomsDossierChargeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsDossierCharge"/> to the customs_dossier_charges table.</summary>
public sealed class CustomsDossierChargeConfiguration : IEntityTypeConfiguration<CustomsDossierCharge>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsDossierCharge> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_dossier_charges");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DossierId);
        _ = builder.Property(e => e.Kind).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.IsDirect);
        _ = builder.Property(e => e.Description).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.TaxRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.SupplierContactId);
        _ = builder.Property(e => e.AssessmentDecisionId);
        _ = builder.Property(e => e.ConsolidationId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.HasOne<CustomsDossier>().WithMany().HasForeignKey(e => e.DossierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.SupplierContactId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(e => e.InvoiceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.DossierId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
