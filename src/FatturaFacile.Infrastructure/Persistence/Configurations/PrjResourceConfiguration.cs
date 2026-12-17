// <copyright file="PrjResourceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjResource"/>.</summary>
public sealed class PrjResourceConfiguration : IEntityTypeConfiguration<PrjResource>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjResource> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_resources");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ResourceType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.InternalHourlyCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.BillingHourlyRate).HasPrecision(18, 2);
        _ = builder.Property(e => e.WeeklyCapacityHours).HasPrecision(5, 2);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId });
    }
}
