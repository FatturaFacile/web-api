// <copyright file="VarroaTreatmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Beekeeping;

/// <summary>Maps <see cref="VarroaTreatment"/> to the bee_varroa_treatments table.</summary>
public sealed class VarroaTreatmentConfiguration : IEntityTypeConfiguration<VarroaTreatment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<VarroaTreatment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bee_varroa_treatments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.HiveIdsJson).HasColumnName("hive_ids");
        _ = builder.Property(e => e.Product).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ActiveSubstance).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.CommercialName).HasMaxLength(120);
        _ = builder.Property(e => e.DrugBatch).HasMaxLength(60);
        _ = builder.Property(e => e.PrescriptionRef).HasMaxLength(80);
        _ = builder.Property(e => e.Veterinarian).HasMaxLength(120);
        _ = builder.Property(e => e.Dosage).HasMaxLength(80);
        _ = builder.Property(e => e.ApplicationMethod).HasMaxLength(40);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Apiary>().WithMany().HasForeignKey(e => e.ApiaryId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ApiaryId, e.WithdrawalEndDate });
    }
}
