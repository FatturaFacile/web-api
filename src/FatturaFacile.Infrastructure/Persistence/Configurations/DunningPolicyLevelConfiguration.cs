// <copyright file="DunningPolicyLevelConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DunningPolicyLevel"/> to the Laravel table "dc_policy_levels".</summary>
public sealed class DunningPolicyLevelConfiguration : IEntityTypeConfiguration<DunningPolicyLevel>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DunningPolicyLevel> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dc_policy_levels");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PolicyId);
        _ = builder.Property(e => e.Level);
        _ = builder.Property(e => e.MinDaysOverdue);
        _ = builder.Property(e => e.WaitDays);
        _ = builder.Property(e => e.DeadlineDays);
        _ = builder.Property(e => e.FeeAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.ChargeInterest);
        _ = builder.Property(e => e.Channels).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.LegalWarning);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<DunningPolicy>().WithMany().HasForeignKey(e => e.PolicyId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.PolicyId, e.Level });
        _ = builder.HasIndex(e => new { e.TenantId, e.PolicyId });
    }
}
