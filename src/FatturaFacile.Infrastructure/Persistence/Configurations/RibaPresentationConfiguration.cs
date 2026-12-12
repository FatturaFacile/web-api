// <copyright file="RibaPresentationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RibaPresentation"/> to the Laravel table "riba_presentations": one per payment batch.
/// </summary>
public sealed class RibaPresentationConfiguration : IEntityTypeConfiguration<RibaPresentation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RibaPresentation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("riba_presentations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PaymentBatchId).IsRequired();
        _ = builder.Property(e => e.SiaCode).HasMaxLength(RibaPresentation.SiaCodeLength).IsRequired();
        _ = builder.Property(e => e.FileName).HasMaxLength(RibaPresentation.FileNameMaxLength);
        _ = builder.Property(e => e.FlatFile);
        _ = builder.Property(e => e.FileSha256).HasMaxLength(64);
        _ = builder.Property(e => e.ExportedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PaymentBatch>().WithMany().HasForeignKey(e => e.PaymentBatchId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.PaymentBatchId).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
