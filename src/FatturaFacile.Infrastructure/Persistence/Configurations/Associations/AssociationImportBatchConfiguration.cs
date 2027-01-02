// <copyright file="AssociationImportBatchConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>Maps <see cref="AssociationImportBatch"/> to the "assoc_import_batches" table.</summary>
public sealed class AssociationImportBatchConfiguration : IEntityTypeConfiguration<AssociationImportBatch>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationImportBatch> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_import_batches");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.OriginalName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.SummaryJson).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
