// <copyright file="ItalianVatVentilationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Mapping of <see cref="ItalianVatVentilation"/> (Laravel table "it_vat_ventilations").
/// </summary>
public sealed class ItalianVatVentilationConfiguration : IEntityTypeConfiguration<ItalianVatVentilation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ItalianVatVentilation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("it_vat_ventilations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EntryDate);
        _ = builder.Property(e => e.GrossTakings).HasPrecision(15, 2);
        _ = builder.Property(e => e.PurchaseBasisJson).HasColumnName("purchase_basis").IsRequired();
        _ = builder.Property(e => e.BreakdownJson).HasColumnName("breakdown").IsRequired();
        _ = builder.Property(e => e.TotalTaxable).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalVat).HasPrecision(15, 2);
        _ = builder.Property(e => e.RegisteredAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.EntryDate });
    }
}
