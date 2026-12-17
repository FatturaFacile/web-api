// <copyright file="ProductionOperationConfirmationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ProductionOperationConfirmation"/>.</summary>
public sealed class ProductionOperationConfirmationConfiguration : IEntityTypeConfiguration<ProductionOperationConfirmation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ProductionOperationConfirmation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_operation_confirmations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.ConfirmationNumber).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.ScrapReason).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductionOrderId });
        _ = builder.HasIndex(e => new { e.TenantId, e.PostingUuid }).IsUnique().HasFilter("posting_uuid IS NOT NULL AND deleted_at IS NULL");
    }
}
