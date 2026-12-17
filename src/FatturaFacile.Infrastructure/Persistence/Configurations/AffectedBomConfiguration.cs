// <copyright file="AffectedBomConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Plm;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AffectedBom"/> to plm_affected_boms.</summary>
public sealed class AffectedBomConfiguration : IEntityTypeConfiguration<AffectedBom>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AffectedBom> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("plm_affected_boms");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ChangeOrderId);
        _ = builder.Property(e => e.BomId);
        _ = builder.Property(e => e.Note).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.ChangeOrderId });
    }
}
