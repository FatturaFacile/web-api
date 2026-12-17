// <copyright file="MrpCapacityBucketConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MrpCapacityBucket"/>.</summary>
public sealed class MrpCapacityBucketConfiguration : IEntityTypeConfiguration<MrpCapacityBucket>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MrpCapacityBucket> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mrp_work_center_capacity_buckets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RunId);
        _ = builder.Property(e => e.WorkCenterId);
        _ = builder.Property(e => e.BucketDate);
        _ = builder.Property(e => e.AvailableMinutes);
        _ = builder.Property(e => e.LoadedMinutes);
        _ = builder.Property(e => e.LoadPercentage).HasPrecision(7, 2);
        _ = builder.Property(e => e.IsOverloaded);
        _ = builder.Property(e => e.AssignedProposalIds).HasSnakeCaseJsonConversion().IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.RunId, e.BucketDate });
    }
}
