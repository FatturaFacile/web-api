// <copyright file="RecurringJournalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RecurringJournal"/> to the Laravel table "gl_recurring_journals".
/// </summary>
public sealed class RecurringJournalConfiguration : IEntityTypeConfiguration<RecurringJournal>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RecurringJournal> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_recurring_journals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(j => j.TenantId);
        _ = builder.Property(j => j.Name).HasMaxLength(RecurringStatuses.NameMaxLength).IsRequired();
        _ = builder.Property(j => j.Description).HasMaxLength(RecurringStatuses.DescriptionMaxLength).IsRequired();
        _ = builder.Property(j => j.Frequency).HasMaxLength(RecurringStatuses.ClassifierMaxLength).IsRequired();
        _ = builder.Property(j => j.StartDate);
        _ = builder.Property(j => j.EndDate);
        _ = builder.Property(j => j.NextRunDate);
        _ = builder.Property(j => j.LastRunDate);
        _ = builder.Property(j => j.ReverseNextDay);
        _ = builder.Property(j => j.Status).HasMaxLength(RecurringStatuses.ClassifierMaxLength).IsRequired();
        _ = builder.Property(j => j.LinesJson).HasColumnName("lines").IsRequired();
        _ = builder.Ignore(j => j.Lines);
        _ = builder.Ignore(j => j.MonthsBetweenRuns);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(j => j.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(j => new { j.TenantId, j.Status, j.NextRunDate });
    }
}
