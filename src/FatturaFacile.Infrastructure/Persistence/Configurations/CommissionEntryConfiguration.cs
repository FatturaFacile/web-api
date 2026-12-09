// <copyright file="CommissionEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CommissionEntry"/> to the Laravel table "agc_entries".
/// </summary>
public sealed class CommissionEntryConfiguration : IEntityTypeConfiguration<CommissionEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CommissionEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("agc_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AgentProfileId);
        _ = builder.Property(e => e.Role).HasMaxLength(EntryRoles.MaxLength).IsRequired();
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.InvoiceItemId);
        _ = builder.Property(e => e.SourceEntryId);
        _ = builder.Property(e => e.RuleId);
        _ = builder.Property(e => e.AccrualBasis).HasMaxLength(AccrualBases.MaxLength).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.AccruedOn);
        _ = builder.Property(e => e.BaseAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.Rate).HasPrecision(9, 4);
        _ = builder.Property(e => e.CommissionAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.CreditedAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.EligibleAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.SettledAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.CollectedRatio).HasPrecision(9, 6);
        _ = builder.Property(e => e.ReconciledRatio).HasPrecision(9, 6);
        _ = builder.Property(e => e.Status).HasMaxLength(EntryStatuses.MaxLength).IsRequired();
        _ = builder.Ignore(e => e.EffectiveAmount);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.InvoiceItemId, e.AgentProfileId, e.Role }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.AgentProfileId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.InvoiceId });
    }
}
