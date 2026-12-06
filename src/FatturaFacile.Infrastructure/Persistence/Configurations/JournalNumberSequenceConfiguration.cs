// <copyright file="JournalNumberSequenceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="JournalNumberSequence"/> to the Laravel table "gl_journal_number_sequences".
/// </summary>
public sealed class JournalNumberSequenceConfiguration : IEntityTypeConfiguration<JournalNumberSequence>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<JournalNumberSequence> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_journal_number_sequences");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.FiscalYearId).IsRequired();
        _ = builder.Property(s => s.LastNumber);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<FiscalYear>().WithMany().HasForeignKey(s => s.FiscalYearId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => new { s.TenantId, s.FiscalYearId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
