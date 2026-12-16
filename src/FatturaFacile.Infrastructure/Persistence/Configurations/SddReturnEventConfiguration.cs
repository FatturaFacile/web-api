// <copyright file="SddReturnEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps the returned direct debits to "sdd_return_events".</summary>
public sealed class SddReturnEventConfiguration : IEntityTypeConfiguration<SddReturnEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SddReturnEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sdd_return_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CollectionItemId);
        _ = builder.Property(e => e.MandateId);
        _ = builder.Property(e => e.ReceivableItemId);
        _ = builder.Property(e => e.ReasonCode).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.ReasonDescription).HasMaxLength(SddReturnEvent.ReasonDescriptionMaxLength);
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.BankFee).HasPrecision(15, 2);
        _ = builder.Property(e => e.SourceFile).HasMaxLength(255);
        _ = builder.Property(e => e.MandateAction).HasMaxLength(20);
        _ = builder.Property(e => e.ReversalJournalId);
        _ = builder.Property(e => e.ProcessedAt);
        _ = builder.Property(e => e.ProcessedBy);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.CollectionItemId).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.ProcessedAt });
    }
}
