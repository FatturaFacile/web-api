// <copyright file="TaxEngineVatCodeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxEngineVatCode"/> to the tax_engine_vat_codes table.</summary>
public sealed class TaxEngineVatCodeConfiguration : IEntityTypeConfiguration<TaxEngineVatCode>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxEngineVatCode> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tax_engine_vat_codes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SortOrder);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.Names).IsRequired();
        _ = builder.Property(e => e.Wordings).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        _ = builder.HasIndex(e => new { e.Country, e.Category });
    }
}
