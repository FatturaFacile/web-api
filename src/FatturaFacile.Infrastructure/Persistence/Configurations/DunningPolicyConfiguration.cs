// <copyright file="DunningPolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DunningPolicy"/> to the Laravel table "sub_dunning_policies".
/// </summary>
public sealed class DunningPolicyConfiguration : IEntityTypeConfiguration<DunningPolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DunningPolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_dunning_policies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.CompanyId);
        _ = builder.Property(p => p.PolicyName).HasMaxLength(DunningPolicy.NameMaxLength).IsRequired();
        _ = builder.Property(p => p.IsDefault);
        _ = builder.Property(p => p.SoftReminderDays);
        _ = builder.Property(p => p.FormalNoticeDays);
        _ = builder.Property(p => p.SuspensionDays);
        _ = builder.Property(p => p.TerminationDays);
        _ = builder.Property(p => p.MaxCollectionRetries);
        _ = builder.Property(p => p.RetryIntervalDays);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => new { p.TenantId, p.IsDefault });
    }
}
