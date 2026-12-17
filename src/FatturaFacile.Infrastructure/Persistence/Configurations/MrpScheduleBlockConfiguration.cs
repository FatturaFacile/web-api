// <copyright file="MrpScheduleBlockConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MrpScheduleBlock"/>.</summary>
public sealed class MrpScheduleBlockConfiguration : IEntityTypeConfiguration<MrpScheduleBlock>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MrpScheduleBlock> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mrp_schedule_blocks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RunId);
        _ = builder.Property(e => e.ProposalId);
        _ = builder.Property(e => e.WorkCenterId);
        _ = builder.Property(e => e.OriginalWorkCenterId);
        _ = builder.Property(e => e.OperationSequence);
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.EndDate);
        _ = builder.Property(e => e.Minutes);
        _ = builder.Property(e => e.Segments).HasSnakeCaseJsonConversion().IsRequired();
        _ = builder.Property(e => e.IsManual);
        _ = builder.HasIndex(e => new { e.TenantId, e.RunId, e.StartDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.ProposalId });
    }
}
