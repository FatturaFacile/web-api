// <copyright file="DunningRecordConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DunningRecord"/> to the Laravel table "sub_dunning_records".
/// </summary>
public sealed class DunningRecordConfiguration : IEntityTypeConfiguration<DunningRecord>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DunningRecord> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_dunning_records");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.SubscriptionId).IsRequired();
        _ = builder.Property(r => r.InvoiceId).IsRequired();
        _ = builder.Property(r => r.DunningPolicyId);
        _ = builder.Property(r => r.DunningLevel);
        _ = builder.Property(r => r.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.ActionTaken).HasMaxLength(40).IsRequired();
        _ = builder.Property(r => r.RetryCount);
        _ = builder.Property(r => r.NextRetryAt);
        _ = builder.Property(r => r.LastFailureReason).HasMaxLength(DunningRecord.ReasonMaxLength);
        _ = builder.Property(r => r.LastActionAt);
        _ = builder.Property(r => r.DaysOverdue);
        _ = builder.Property(r => r.CommunicationsLog).IsRequired();
        _ = builder.Property(r => r.ResolvedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Subscription>().WithMany().HasForeignKey(r => r.SubscriptionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.InvoiceId, r.Status });
        _ = builder.HasIndex(r => r.SubscriptionId);
    }
}
