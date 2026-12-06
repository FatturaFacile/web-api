// <copyright file="PeriodCloseTaskConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PeriodCloseTask"/> to "gl_period_close_tasks".
/// </summary>
public sealed class PeriodCloseTaskConfiguration : IEntityTypeConfiguration<PeriodCloseTask>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PeriodCloseTask> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_period_close_tasks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.FiscalPeriodId);
        _ = builder.Property(t => t.Title).HasMaxLength(FiscalCalendarRules.TaskTitleMaxLength).IsRequired();
        _ = builder.Property(t => t.Description).HasMaxLength(FiscalCalendarRules.TaskDescriptionMaxLength);
        _ = builder.Property(t => t.IsBlocking);
        _ = builder.Property(t => t.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(t => t.CompletedBy);
        _ = builder.Property(t => t.CompletedAt);
        _ = builder.Property(t => t.CompletionNote).HasMaxLength(FiscalCalendarRules.TaskNoteMaxLength);
        _ = builder.Ignore(t => t.IsOpenBlocking);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<FiscalPeriod>().WithMany().HasForeignKey(t => t.FiscalPeriodId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(t => new { t.FiscalPeriodId, t.Status });
    }
}
