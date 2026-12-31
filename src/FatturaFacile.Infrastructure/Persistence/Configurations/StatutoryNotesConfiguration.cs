// <copyright file="StatutoryNotesConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.StatutoryFinancials;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="StatutoryNotes"/> to "sfs_notes_workspaces".</summary>
public sealed class StatutoryNotesConfiguration : IEntityTypeConfiguration<StatutoryNotes>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StatutoryNotes> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sfs_notes_workspaces");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(n => n.TenantId);
        _ = builder.Property(n => n.DossierId);
        _ = builder.Property(n => n.TaxonomyVersion).HasMaxLength(40).IsRequired();
        _ = builder.Property(n => n.TablesJson).IsRequired();
        _ = builder.Property(n => n.SectionsJson).IsRequired();
        _ = builder.Property(n => n.SourcesJson).IsRequired();
        _ = builder.Property(n => n.PopulatedAt);
        _ = builder.HasOne<StatutoryDossier>().WithMany().HasForeignKey(n => n.DossierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(n => new { n.TenantId, n.DossierId });
    }
}
