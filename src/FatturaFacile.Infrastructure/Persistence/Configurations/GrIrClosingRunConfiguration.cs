// <copyright file="GrIrClosingRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the GR/IR closings to "grir_closing_runs": one closing per tenant and period.
/// </summary>
public sealed class GrIrClosingRunConfiguration : IEntityTypeConfiguration<GrIrClosingRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GrIrClosingRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("grir_closing_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.PeriodKey).HasMaxLength(255).IsRequired();
        _ = builder.Property(r => r.PeriodEnd);
        _ = builder.Property(r => r.Status).HasMaxLength(255).IsRequired();
        _ = builder.Property(r => r.ReversalStatus).HasMaxLength(255).IsRequired();
        _ = builder.Property(r => r.ReversalDate);
        _ = builder.Property(r => r.AccountingStandard).HasMaxLength(255).IsRequired();
        _ = builder.Property(r => r.ClearingAccountCode).HasMaxLength(255).IsRequired();
        _ = builder.Property(r => r.AccruedAccountCode).HasMaxLength(255).IsRequired();
        _ = builder.Property(r => r.Currency).HasMaxLength(10).IsRequired();
        _ = builder.Property(r => r.TotalAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.LineCount);
        _ = builder.Property(r => r.JournalEntryId);
        _ = builder.Property(r => r.ReversalJournalEntryId);
        _ = builder.Property(r => r.PostedAt);
        _ = builder.Property(r => r.ReversedAt);
        _ = builder.Property(r => r.RunBy);
        _ = builder.Property(r => r.ReversedBy);
        _ = builder.Property(r => r.ReversalReason).HasMaxLength(500);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.PeriodKey }).IsUnique();
    }
}
