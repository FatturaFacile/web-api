// <copyright file="PrjMilestoneConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjMilestone"/>.</summary>
public sealed class PrjMilestoneConfiguration : IEntityTypeConfiguration<PrjMilestone>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjMilestone> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_milestones");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.PhaseId);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.MilestoneDate);
        _ = builder.Property(e => e.BillingPercentage).HasPrecision(5, 2);
        _ = builder.Property(e => e.BillingAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.IsCompleted);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.IsBilled);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId });
    }
}
