// <copyright file="AttTimeBankLedgerConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AttTimeBankLedger"/>.</summary>
public sealed class AttTimeBankLedgerConfiguration : IEntityTypeConfiguration<AttTimeBankLedger>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AttTimeBankLedger> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("att_time_bank_ledgers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.GleitzeitBalanceMinutes);
        _ = builder.Property(e => e.UeberzeitArgBalanceMinutes);
        _ = builder.Property(e => e.YtdYear);
        _ = builder.Property(e => e.TeleworkDaysYtd);
        _ = builder.Property(e => e.TotalWorkingDaysYtd);
        _ = builder.Property(e => e.TeleworkPercentageYtd).HasPrecision(5, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
