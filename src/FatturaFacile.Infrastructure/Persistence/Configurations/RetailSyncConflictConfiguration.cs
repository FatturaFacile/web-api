// <copyright file="RetailSyncConflictConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="RetailSyncConflict"/>.</summary>
public sealed class RetailSyncConflictConfiguration : IEntityTypeConfiguration<RetailSyncConflict>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RetailSyncConflict> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("retail_sync_conflicts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ClientUuid);
        _ = builder.Property(e => e.PosTerminalId);
        _ = builder.Property(e => e.Reason).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Message).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.PayloadJson).IsRequired();
        _ = builder.Property(e => e.Resolution).HasMaxLength(190);
        _ = builder.Property(e => e.ResolvedAt);
        _ = builder.Property(e => e.ResolvedBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.ClientUuid }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
