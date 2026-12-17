// <copyright file="ManufacturingMesDeclarationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingMesDeclaration"/>.</summary>
public sealed class ManufacturingMesDeclarationConfiguration : IEntityTypeConfiguration<ManufacturingMesDeclaration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingMesDeclaration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_mes_production_declarations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PhaseId);
        _ = builder.Property(e => e.OperatorId);
        _ = builder.Property(e => e.GoodQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.ScrapQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.DefectReason);
        _ = builder.Property(e => e.Note).HasMaxLength(500);
        _ = builder.Property(e => e.DeclaredAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.PhaseId });
    }
}
