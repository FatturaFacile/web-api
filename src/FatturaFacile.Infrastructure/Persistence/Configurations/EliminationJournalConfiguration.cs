// <copyright file="EliminationJournalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="EliminationJournal"/> to "cons_elimination_journals".</summary>
public sealed class EliminationJournalConfiguration : IEntityTypeConfiguration<EliminationJournal>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EliminationJournal> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cons_elimination_journals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PerimeterId);
        _ = builder.Property(e => e.IsAutomatic);
        _ = builder.Property(e => e.NodeId);
        _ = builder.Property(e => e.Number).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Phase).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.DescriptionKey).HasMaxLength(80);
        _ = builder.Property(e => e.DescriptionParamsJson);
        _ = builder.Property(e => e.Rationale).HasMaxLength(2000);
        _ = builder.HasOne<GroupPerimeter>().WithMany().HasForeignKey(e => e.PerimeterId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PerimeterId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
