// <copyright file="IntercompanyReconciliationBatchConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntercompanyReconciliationBatch"/>.
/// </summary>
public sealed class IntercompanyReconciliationBatchConfiguration : IEntityTypeConfiguration<IntercompanyReconciliationBatch>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<IntercompanyReconciliationBatch> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.ToTable("ic_reconciliation_batches");
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.HasIndex(e => new { e.GroupId, e.AsOfDate });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
