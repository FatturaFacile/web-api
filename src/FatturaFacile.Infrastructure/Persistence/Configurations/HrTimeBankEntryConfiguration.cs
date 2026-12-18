// <copyright file="HrTimeBankEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TimeBankEntry"/> to the hr_time_bank_entries table.</summary>
public sealed class HrTimeBankEntryConfiguration : IEntityTypeConfiguration<TimeBankEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TimeBankEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_time_bank_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.EntryType).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.Minutes);
        _ = builder.Property(e => e.EffectiveDate);
        _ = builder.Property(e => e.ExpiresOn);
        _ = builder.Property(e => e.SourceKey).HasMaxLength(191);
        _ = builder.Property(e => e.CappedMinutes);
        _ = builder.Property(e => e.Reason);
        _ = builder.Property(e => e.ActorId);
        _ = builder.Property(e => e.ActorName).HasMaxLength(191);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.EffectiveDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.SourceKey });
    }
}
