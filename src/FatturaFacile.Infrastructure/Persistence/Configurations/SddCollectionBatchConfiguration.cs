// <copyright file="SddCollectionBatchConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SddCollectionBatch"/> to the "sdd_collection_batches" table.</summary>
public sealed class SddCollectionBatchConfiguration : IEntityTypeConfiguration<SddCollectionBatch>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SddCollectionBatch> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sdd_collection_batches");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BankAccountId);
        _ = builder.Property(e => e.BatchReference).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Scheme).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.CollectionDate);
        _ = builder.Property(e => e.CreditorIdentifier).HasMaxLength(35).IsRequired();
        _ = builder.Property(e => e.CbiCuc).HasMaxLength(8);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ItemsCount);
        _ = builder.Property(e => e.TotalAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.MessageId).HasMaxLength(35);
        _ = builder.Property(e => e.XmlContent);
        _ = builder.Property(e => e.XmlSha256).HasMaxLength(64);
        _ = builder.Property(e => e.PrenotificationWaived);
        _ = builder.Property(e => e.ExportedAt);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.HasIndex(e => e.Status);
        _ = builder.HasIndex(e => new { e.TenantId, e.BatchReference }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
