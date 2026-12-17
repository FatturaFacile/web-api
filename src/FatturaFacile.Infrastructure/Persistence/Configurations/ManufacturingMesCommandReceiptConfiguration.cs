// <copyright file="ManufacturingMesCommandReceiptConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingMesCommandReceipt"/>.</summary>
public sealed class ManufacturingMesCommandReceiptConfiguration : IEntityTypeConfiguration<ManufacturingMesCommandReceipt>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingMesCommandReceipt> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_mes_command_receipts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.IdempotencyKey).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Command).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.PhaseId);
        _ = builder.HasIndex(e => new { e.TenantId, e.IdempotencyKey }).IsUnique();
    }
}
