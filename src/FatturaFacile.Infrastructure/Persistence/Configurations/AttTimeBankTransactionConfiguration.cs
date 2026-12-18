// <copyright file="AttTimeBankTransactionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AttTimeBankTransaction"/>.</summary>
public sealed class AttTimeBankTransactionConfiguration : IEntityTypeConfiguration<AttTimeBankTransaction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AttTimeBankTransaction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("att_time_bank_transactions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LedgerId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.TimesheetId);
        _ = builder.Property(e => e.MonthlyClosureId);
        _ = builder.Property(e => e.Bucket).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Type).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Minutes);
        _ = builder.Property(e => e.BalanceAfterMinutes);
        _ = builder.Property(e => e.EffectiveDate);
        _ = builder.Property(e => e.ReasonCode).HasMaxLength(60);
        _ = builder.Property(e => e.ReferenceType).HasMaxLength(60);
        _ = builder.Property(e => e.ReferenceId);
        _ = builder.Property(e => e.Notes).HasMaxLength(1000);
        _ = builder.Property(e => e.CreatedByUserId);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.EffectiveDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.TimesheetId });
    }
}
